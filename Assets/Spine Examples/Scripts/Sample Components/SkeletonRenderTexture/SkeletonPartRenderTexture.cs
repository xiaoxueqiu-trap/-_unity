using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Spine.Unity.Examples
{
	/// <summary>
	/// 针对 SkeletonRenderSeparator 拆分出来的单个 SkeletonPartsRenderer 的 RenderTexture 版本。
	/// 每个 part 各自渲染到自己的 RenderTexture，并用一个 quad（例如 mat_menghuan）绘制，
	/// 这样前后两半仍保持各自的 SortingGroup 排序，中间的植物可以正常夹在中间。
	/// </summary>
	[RequireComponent(typeof(SkeletonPartsRenderer))]
	[DisallowMultipleComponent]
	public class SkeletonPartRenderTexture : SkeletonRenderTextureBase
	{
		[Tooltip("要渲染的 SkeletonPartsRenderer，留空则自动取本物体上的组件")]
		public SkeletonPartsRenderer partsRenderer;

		protected MeshRenderer meshRenderer;
		protected MeshFilter meshFilter;
		protected MeshRenderer quadMeshRenderer;
		protected MeshFilter quadMeshFilter;

		private MaterialPropertyBlock propertyBlock;
		private readonly List<Material> materials = new List<Material>();

		protected override void Awake()
		{
			base.Awake();

			if (partsRenderer == null)
				partsRenderer = GetComponent<SkeletonPartsRenderer>();

			meshRenderer = partsRenderer.MeshRenderer;
			meshFilter = partsRenderer.MeshFilter;

			if (targetCamera == null)
				targetCamera = Camera.main;

			propertyBlock = new MaterialPropertyBlock();
		}

		void OnEnable()
		{
			// 延迟到启用时才创建 quad，默认关闭时不产生额外物体/材质开销
			if (quad == null)
				CreateQuadChild();

			partsRenderer.OnMeshAndMaterialsUpdated += RenderOntoQuad;

			// 原始 part 不再直接绘制，改由 quad 显示
			meshRenderer.forceRenderingOff = true;

			if (quadMeshRenderer)
				quadMeshRenderer.gameObject.SetActive(true);
		}

		void OnDisable()
		{
			if (partsRenderer != null)
				partsRenderer.OnMeshAndMaterialsUpdated -= RenderOntoQuad;

			if (meshRenderer != null)
				meshRenderer.forceRenderingOff = false;

			if (quadMeshRenderer)
				quadMeshRenderer.gameObject.SetActive(false);

			if (renderTexture)
				RenderTexture.ReleaseTemporary(renderTexture);
			allocatedRenderTextureSize = Vector2Int.zero;
		}

		void CreateQuadChild()
		{
			quad = new GameObject(this.name + " RenderTexture", typeof(MeshRenderer), typeof(MeshFilter));

			// 关键：挂在 part 下面，自动继承该 part 的 SortingGroup 排序（夹心效果靠它）
			quad.transform.SetParent(this.transform, false);
			quad.transform.localPosition = Vector3.zero;
			quad.transform.localRotation = Quaternion.identity;
			quad.transform.localScale = Vector3.one;
			quad.layer = meshRenderer.gameObject.layer;

			quadMeshRenderer = quad.GetComponent<MeshRenderer>();
			quadMeshFilter = quad.GetComponent<MeshFilter>();

			quadMeshRenderer.sortingOrder = meshRenderer.sortingOrder;
			quadMeshRenderer.sortingLayerID = meshRenderer.sortingLayerID;

			quadMesh = new Mesh();
			quadMesh.MarkDynamic();
			quadMesh.name = "RenderTexture Quad";
			quadMesh.hideFlags = HideFlags.DontSaveInBuild | HideFlags.DontSaveInEditor;

			if (quadMaterial != null)
				quadMeshRenderer.material = new Material(quadMaterial);
			else
				quadMeshRenderer.material = new Material(Shader.Find("Spine/RenderQuad"));
		}

		void RenderOntoQuad(SkeletonPartsRenderer part)
		{
			if (meshFilter == null && partsRenderer != null)
				meshFilter = partsRenderer.MeshFilter;

			Mesh mesh = (meshFilter != null) ? meshFilter.sharedMesh : null;
			if (mesh == null)
			{
				AssignNullMeshAtQuad();
				return;
			}

			Vector3 size = mesh.bounds.size;
			if (size.x == 0f || size.y == 0f)
			{
				AssignNullMeshAtQuad();
				return;
			}

			PrepareForMesh();
			RenderToRenderTexture();
			AssignAtQuadForChild();
		}

		protected void PrepareForMesh()
		{
			// 取 part 网格包围盒的四个角，换算到屏幕空间，避免旋转/透视造成误差
			Bounds boundsLocalSpace = meshFilter.sharedMesh.bounds;
			Vector3 localCorner0 = boundsLocalSpace.min - new Vector3(texture_size_add.z, texture_size_add.w, 0);
			Vector3 localCorner3 = boundsLocalSpace.max + new Vector3(texture_size_add.x, texture_size_add.y, 0);
			Vector3 localCorner1 = new Vector3(localCorner0.x, localCorner3.y, localCorner0.z);
			Vector3 localCorner2 = new Vector3(localCorner3.x, localCorner0.y, localCorner3.z);

			Vector3 worldCorner0 = transform.TransformPoint(localCorner0);
			Vector3 worldCorner1 = transform.TransformPoint(localCorner1);
			Vector3 worldCorner2 = transform.TransformPoint(localCorner2);
			Vector3 worldCorner3 = transform.TransformPoint(localCorner3);

			Vector3 screenCorner0 = targetCamera.WorldToScreenPoint(worldCorner0);
			Vector3 screenCorner1 = targetCamera.WorldToScreenPoint(worldCorner1);
			Vector3 screenCorner2 = targetCamera.WorldToScreenPoint(worldCorner2);
			Vector3 screenCorner3 = targetCamera.WorldToScreenPoint(worldCorner3);

			float averageScreenDepth = (screenCorner0.z + screenCorner1.z + screenCorner2.z + screenCorner3.z) / 4.0f;
			screenCorner0.z = screenCorner1.z = screenCorner2.z = screenCorner3.z = averageScreenDepth;
			worldCornerNoDistortion0 = targetCamera.ScreenToWorldPoint(screenCorner0);
			worldCornerNoDistortion1 = targetCamera.ScreenToWorldPoint(screenCorner1);
			worldCornerNoDistortion2 = targetCamera.ScreenToWorldPoint(screenCorner2);
			worldCornerNoDistortion3 = targetCamera.ScreenToWorldPoint(screenCorner3);

			Vector3 screenSpaceMin, screenSpaceMax;
			PrepareTextureMapping(out screenSpaceMin, out screenSpaceMax,
				screenCorner0, screenCorner1, screenCorner2, screenCorner3);
			PrepareCommandBuffer(targetCamera, screenSpaceMin, screenSpaceMax);
		}

		protected void PrepareCommandBuffer(Camera targetCamera, Vector3 screenSpaceMin, Vector3 screenSpaceMax)
		{
			commandBuffer.Clear();
			commandBuffer.SetRenderTarget(renderTexture);
			commandBuffer.ClearRenderTarget(true, true, Color.clear);

			commandBuffer.SetViewMatrix(targetCamera.worldToCameraMatrix);

			Matrix4x4 projectionMatrix = CalculateProjectionMatrix(targetCamera,
				screenSpaceMin, screenSpaceMax, targetCamera.pixelRect.size);
			commandBuffer.SetProjectionMatrix(projectionMatrix);

			Vector2 targetViewportSize = new Vector2(
				screenSpaceMax.x - screenSpaceMin.x,
				screenSpaceMax.y - screenSpaceMin.y);
			Rect viewportRect = new Rect(Vector2.zero, targetViewportSize * downScaleFactor);
			commandBuffer.SetViewport(viewportRect);
		}

		protected void RenderToRenderTexture()
		{
			meshRenderer.GetPropertyBlock(propertyBlock);
			meshRenderer.GetSharedMaterials(materials);

			for (int i = 0; i < materials.Count; i++)
			{
				foreach (int shaderPass in shaderPasses)
					commandBuffer.DrawMesh(meshFilter.sharedMesh, transform.localToWorldMatrix,
						materials[i], meshRenderer.subMeshStartIndex + i, shaderPass, propertyBlock);
			}
			Graphics.ExecuteCommandBuffer(commandBuffer);
		}

		// quad 是 part 的子物体，保持 local 恒等变换，用 part 的局部空间算顶点
		protected void AssignAtQuadForChild()
		{
			Transform quadTransform = quad.transform;
			quadTransform.localPosition = Vector3.zero;
			quadTransform.localRotation = Quaternion.identity;
			quadTransform.localScale = Vector3.one;

			Vector3 v0 = quadTransform.InverseTransformPoint(worldCornerNoDistortion0);
			Vector3 v1 = quadTransform.InverseTransformPoint(worldCornerNoDistortion1);
			Vector3 v2 = quadTransform.InverseTransformPoint(worldCornerNoDistortion2);
			Vector3 v3 = quadTransform.InverseTransformPoint(worldCornerNoDistortion3);
			Vector3[] vertices = new Vector3[4] { v0, v1, v2, v3 };

			quadMesh.vertices = vertices;

			int[] indices = new int[6] { 0, 1, 2, 2, 1, 3 };
			quadMesh.triangles = indices;

			Vector3[] normals = new Vector3[4] {
				-Vector3.forward,
				-Vector3.forward,
				-Vector3.forward,
				-Vector3.forward
			};
			quadMesh.normals = normals;

			float maxU = (float)usedRenderTextureSize.x / (float)allocatedRenderTextureSize.x;
			float maxV = (float)usedRenderTextureSize.y / (float)allocatedRenderTextureSize.y;
			if (downScaleFactor.x < 1 || downScaleFactor.y < 1)
			{
				maxU = downScaleFactor.x * (float)screenSize.x / (float)allocatedRenderTextureSize.x;
				maxV = downScaleFactor.y * (float)screenSize.y / (float)allocatedRenderTextureSize.y;
			}
			Vector2[] uv = new Vector2[4] {
				new Vector2(uvCorner0.x * maxU, uvCorner0.y * maxV),
				new Vector2(uvCorner1.x * maxU, uvCorner1.y * maxV),
				new Vector2(uvCorner2.x * maxU, uvCorner2.y * maxV),
				new Vector2(uvCorner3.x * maxU, uvCorner3.y * maxV),
			};
			quadMesh.uv = uv;
			AssignMeshAtRenderer();
		}

		protected override void AssignMeshAtRenderer()
		{
			quadMeshFilter.mesh = quadMesh;

			Material mat = quadMeshRenderer.sharedMaterial;
			if (mat == null)
				return;

			mat.mainTexture = this.renderTexture;

			// mat_menghuan 用 _Alpha 控制整体透明度；其它材质退回 _Color
			if (mat.HasProperty("_Alpha"))
				mat.SetFloat("_Alpha", color.a);
			else
				mat.color = color;
		}

		protected void AssignNullMeshAtQuad()
		{
			if (quadMeshFilter != null)
				quadMeshFilter.mesh = null;
		}
	}
}

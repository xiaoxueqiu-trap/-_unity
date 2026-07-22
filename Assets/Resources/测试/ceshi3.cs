using UnityEngine;
using System.Collections.Generic;
using Spine.Unity;
using System.Linq;

/// <summary>
/// Spine���������Ч�����ʵ���Ųʽ�����ӰЧ��
/// </summary>
public class SpinePhantomComponent : MonoBehaviour
{
    // ��Ա����
    [Range(0f, 1f)] public float summonTime = 0.1f; // �ٻ�ʱ����

    [Range(0.1f, 5f)] public float colorChangeSpeed = 5f; // ��ɫ�仯����

    [Range(0.5f, 3f)] public float phantomDuration = 1.5f; // �������ʱ��

    [Range(0.1f, 1f)] public float initialAlpha = 1f; // ��ʼ͸����

    public GameObject phantomPrefab; // ����Ԥ����

    private float summonTimer = 0; // �ٻ���ʱ��

    private SkeletonRenderer mecanimRenderer; // ������Ⱦ�����

    private MeshRenderer meshRenderer; // ������Ⱦ�����

    private List<MeshRenderer> renderers; // ��Ⱦ���б�

    private float colorCounter = 0; // ��ɫ������

    private const float PHANTOM_POSITION_Z_OFFSET = 1f; // ����Z��λ��ƫ����

    // ��Ա����
    // ��ʼ��
    private void Start()
    {
        renderers = new(); // ��ʼ����Ⱦ���б�
        mecanimRenderer = GetComponent<SkeletonRenderer>(); // ��ȡ������Ⱦ��
        meshRenderer = GetComponent<MeshRenderer>(); // ��ȡ������Ⱦ��
        if (mecanimRenderer == null || meshRenderer == null)
            Debug.Log("SpinePhantomComponent: ȱʧ��Ҫ����� mecanimRenderer �� meshRenderer!");
    }

    // ��ʱ��Ϊ
    private void Update()
    {
        transform.position -= new Vector3(1, 0, 0) * Time.deltaTime;
        if (transform.position.x < 1)
            transform.position += new Vector3(9, 0, 0);
        summonTimer += Time.deltaTime; // �����ٻ���ʱ��
        if (summonTimer >= summonTime) // �ﵽ�ٻ����
        {
            summonTimer = 0; // ���ü�ʱ��
            CreatePhantom(); // �����»���
        }
        UpdateAndCleanPhantoms(); // ���»�����ɫ��͸����
    }

    /// <summary>
    /// ����һ���µĻ��񸱱�
    /// </summary>
    private void CreatePhantom()
    {
        MeshFilter meshFilter = mecanimRenderer.GetComponent<MeshFilter>(); // ��ȡ���������
        if (meshFilter == null || meshRenderer == null) return; // �������Ƿ����
        GameObject phantom = global.instance_create(phantomPrefab, transform.position, Quaternion.identity,"default",1); // ʵ��������Ԥ����
        // ���û����������
        phantom.transform.localScale = transform.localScale; // ���û�������
        Vector3 pos = transform.position; // ��ȡ��ǰλ��
        pos.z = meshRenderer.transform.position.z + PHANTOM_POSITION_Z_OFFSET; // ����Z��λ�ã�ȷ����Ⱦ˳��
        phantom.transform.position = pos; // Ӧ��λ��
        MeshRenderer phantomMesh = phantom.GetComponent<MeshRenderer>(); // ��ȡ����Ĺ�����Ⱦ��
        MeshFilter phantomFilter = phantom.GetComponent<MeshFilter>(); // ��ȡ��������������
        phantomFilter.mesh = Instantiate(meshFilter.mesh); // ������������
        phantomMesh.material = new Material(Shader.Find(ShaderConstant.TINT_SPINE_SHADER)); // ���Ʋ���
        // ���û�����ɫ������
        Color phantomColor = Color.HSVToRGB(colorCounter, 1f, 1f); // ת��ΪRGB
        phantomColor.a = initialAlpha; // ���ó�ʼ͸����
        //Debug.Log("Phantom Color: " + phantomColor);
        phantomMesh.material.SetColor(ShaderConstant.COLOR_SHADER_PARAM, phantomColor); // ���ò�����ɫ
        phantomMesh.material.SetInt(ShaderConstant.TINT_SPINE_SHADER_ALPHA_INPUT_PARAM, 1); // ����͸���Ȳü�
        phantomMesh.material.SetTexture(ShaderConstant.MAIN_TEX_SHADER_PARAM
            , meshRenderer.material.GetTexture(ShaderConstant.MAIN_TEX_SHADER_PARAM)); // ���ò�����ɫ
        colorCounter = (colorCounter + Time.deltaTime * colorChangeSpeed) % 1f; // ������ɫ������
        // ���ӵ���Ⱦ���б�
        renderers.Add(phantomMesh);
    }

    /// <summary>
    /// �������л������ɫ��͸����
    /// </summary>
    private void UpdateAndCleanPhantoms()
    {
        for (int i = renderers.Count - 1; i >= 0; i--)
        {
            MeshRenderer mr = renderers[i];
            if (mr == null) continue;

            // ��ȡ��ǰ��ɫ
            Color currentTint = mr.material.GetColor(ShaderConstant.COLOR_SHADER_PARAM);
            currentTint.a -= Time.deltaTime / phantomDuration;
            mr.material.SetColor(ShaderConstant.COLOR_SHADER_PARAM, currentTint);

            if (currentTint.a <= 0.01f)
            {
                Destroy(mr.gameObject);
                renderers.RemoveAt(i); // �������������������
            }
        }
    }
}

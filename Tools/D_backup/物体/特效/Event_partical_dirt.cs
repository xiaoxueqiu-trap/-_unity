using UnityEngine;

public class ParticlePlaneEmitter : MonoBehaviour
{
    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        // 关键：设置Shape为Rectangle，但让系统不处理方向
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Rectangle;
        shape.randomDirectionAmount = 0; // 关闭随机方向，后续用脚本覆盖

        var main = ps.main;
        main.startSpeed = 5f; // 根据需求调整
    }

    void LateUpdate()
    {
        if (particles == null || particles.Length < ps.main.maxParticles)
            particles = new ParticleSystem.Particle[ps.main.maxParticles];

        int numParticlesAlive = ps.GetParticles(particles);

        // 获取矩形的变换信息
        Transform rectTransform = ps.transform;
        Vector3 rectNormal = rectTransform.forward; // 矩形的法线方向（垂直于平面）
        Vector3 rectRight = rectTransform.right;
        Vector3 rectUp = rectTransform.up;

        for (int i = 0; i < numParticlesAlive; i++)
        {
            // 只在粒子刚发射时设置方向（可以通过速度是否为0来判断，但不完全准确）
            // 更准确的方式：可以在Start中记录发射时间，但这里简化为每帧覆盖
            // 如果只想设置一次，可以使用ParticleSystem.Particle的剩余寿命和初始寿命比较

            // 生成一个在矩形平面内的随机方向
            Vector2 randomDir2D = Random.insideUnitCircle.normalized;
            Vector3 emitDirection = (rectRight * randomDir2D.x + rectUp * randomDir2D.y).normalized;

            // 设置粒子速度（即方向 * 速度大小）
            particles[i].velocity = emitDirection * particles[i].startLifetime;
        }

        ps.SetParticles(particles, numParticlesAlive);
    }
}

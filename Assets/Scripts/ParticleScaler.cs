using UnityEngine;
using System.Collections;

[RequireComponent(typeof(ParticleSystem))]
[ExecuteInEditMode()]
public class ParticleScaler : MonoBehaviour
{
    public ParticleSystem ps;
    public float rad;
    void Start()
    {
        ParticleSystem.ShapeModule shapeModule = ps.shape;
        shapeModule.radius = rad;
        ps.Play();
    }
    //ParticleSystem m_System;
    //ParticleSystem.Particle[] m_Particles;
    //public float m_Size = 1.0f;
    //public float m_StartSpeed = 1.0f;

    //private void LateUpdate()
    //{
    //    InitializeIfNeeded();

    //    // GetParticles is allocation free because we reuse the m_Particles buffer between updates
    //    int numParticlesAlive = m_System.GetParticles(m_Particles);
    //    ParticleSystem.MainModule main = m_System.main;

    //    float currentScale = (transform.localScale.x + transform.localScale.y + transform.localScale.z) / 3.0f;
    //    main.startSize = m_StartSpeed * currentScale;
    //    for (int i = 0; i < numParticlesAlive; i++)
    //    {
    //        m_Particles[i].startSize = currentScale;
    //    }

    //    m_System.SetParticles(m_Particles, numParticlesAlive);

    //}

    //void InitializeIfNeeded()
    //{

    //    if (m_System == null)
    //        m_System = GetComponent<ParticleSystem>();

    //    if (m_Particles == null || m_Particles.Length < m_System.main.maxParticles)
    //        m_Particles = new ParticleSystem.Particle[m_System.main.maxParticles];
    //}

}
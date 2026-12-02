using UnityEngine;

namespace Shadery
{
    /// <summary>Tryb Play: ruch tam i z powrotem wzdłuż osi X (kula sterująca nad rzędem platform). LPM – zatrzymaj / wznów.</summary>
    public class PingPongMover : DemoActionBase
    {
        public float minX = -5f;
        public float maxX = 5f;
        public float speed = 1.5f;
        public bool moving = true;

        float m_T;

        public override void OnSecondaryAction() => moving = !moving;

        void Update()
        {
            if (!moving) return;
            m_T += Time.deltaTime * speed;
            Vector3 p = transform.position;
            p.x = Mathf.Lerp(minX, maxX, Mathf.PingPong(m_T / Mathf.Max(0.01f, maxX - minX) * 2f, 1f));
            transform.position = p;
        }
    }
}

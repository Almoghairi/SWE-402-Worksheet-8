using UnityEngine;

public class BurstParticleInput : MonoBehaviour
{
    public ParticleSystem burstParticles;
    public KeyCode playKey = KeyCode.B;

    private void Update()
    {
        if (burstParticles != null && Input.GetKeyDown(playKey))
        {
            burstParticles.Play();
        }
    }
}

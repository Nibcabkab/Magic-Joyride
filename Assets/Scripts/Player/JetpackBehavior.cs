using UnityEngine;

public class JetpackBehavior : MonoBehaviour
{
    private ParticleSystem _jetpackParticles;

    void Start()
    {
        _jetpackParticles = GetComponent<ParticleSystem>();
    }

    public void EnableJetpack()
    {
        var jetpackEmission = _jetpackParticles.emission;
        jetpackEmission.enabled = true;
        var jetpackVelocity = _jetpackParticles.velocityOverLifetime;
        jetpackVelocity.x = -SpeedManager.GetInstance().GetSpeed() / 2;
    }

    public void DisableJetpack()
    {
        var jetpackEmission = _jetpackParticles.emission;
        jetpackEmission.enabled = false;
    }
}

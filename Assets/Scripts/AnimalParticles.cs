using UnityEngine;

public class AnimalParticles : MonoBehaviour
{
    private ParticleSystem ps;
    private AnimalData animalData;

    public void Setup(AnimalRarity rarity)
    {
        ps = GetComponent<ParticleSystem>();
        if (ps == null) return;

        var main = ps.main;
        switch (rarity)
        {
            case AnimalRarity.Common:
                main.startColor = Color.white;
                break;
            case AnimalRarity.Rare:
                main.startColor = Color.blue;
                break;
            case AnimalRarity.Epic:
                main.startColor = new Color(1f, 0.84f, 0f); // Gold
                break;
        }

        ps.Stop();
    }

    public void ToggleParticles(bool active)
    {
        if (ps == null) return;
        if (active) ps.Play();
        else ps.Stop();
    }

    public void PlayBurst()
    {
        if (ps == null) return;
        ps.Emit(15); // Reduced from 50 for subtlety
    }
}

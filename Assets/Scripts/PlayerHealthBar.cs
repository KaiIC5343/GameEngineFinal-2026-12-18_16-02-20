using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] PlayerController player;
    [SerializeField] private int livesLeft;
    public Image hpIcon;
    private List<Image> icons = new();

    private void OnEnable()
    {
        player.PlayerHealthChanged += UpdateHealthBar;
    }

    private void Start()
    {
        UpdateHealthBar(player.currentHealth);
    }

    private void UpdateHealthBar(int health)
    {
        livesLeft = health;
        for (int i = 0; i < livesLeft; ++i)
        {
            Image icon = Instantiate(hpIcon);
            icon.rectTransform.SetParent(transform, false);
            icons.Add(icon);
        }
    }

}

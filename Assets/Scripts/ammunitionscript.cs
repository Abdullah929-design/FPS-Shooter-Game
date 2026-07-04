using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ammunitionscript : MonoBehaviour
{
    public int maxAmmo = 10;
    public int currentAmmo;
    public TextMeshProUGUI ammoText;

    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    public void Shoot()
    {
        if (currentAmmo > 0)
        {
            currentAmmo--;
            UpdateAmmoUI();
        }
    }

    void UpdateAmmoUI()
    {
        ammoText.text = "Ammo: " + currentAmmo;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            currentAmmo = maxAmmo;
            UpdateAmmoUI();
        }
    }
}
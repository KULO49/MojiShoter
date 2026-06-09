using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HPMover : MonoBehaviour
{
    public int maxHp = 10;
    private int currentHP;
    public Slider hpSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHP = maxHp;
        hpSlider.maxValue = maxHp;
        hpSlider.value = currentHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        hpSlider.value = currentHP;
        if (currentHP == 0)
        {
            Destroy(gameObject);
            SceneManager.LoadScene("ResultScene");
        }
    }
}

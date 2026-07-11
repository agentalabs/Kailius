using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using TMPro;

public class Stats : MonoBehaviour {

    [SerializeField] private int health = 200;
    [SerializeField] private int power = 0;
    [SerializeField] private int attackDamage = 100;
    [SerializeField] private int defense = 0;

    [FormerlySerializedAs("camera")] [SerializeField] private GameObject mainCamera;
    [SerializeField] private GameObject stats;


    [SerializeField] private Image hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite heart190;
    [SerializeField] private Sprite heart180;
    [SerializeField] private Sprite heart170;
    [SerializeField] private Sprite heart160;
    [SerializeField] private Sprite heart150;
    [SerializeField] private Sprite heart140;
    [SerializeField] private Sprite heart130;
    [SerializeField] private Sprite heart120;
    [SerializeField] private Sprite heart110;
    [SerializeField] private Sprite heart100;
    [SerializeField] private Sprite heart90;
    [SerializeField] private Sprite heart80;
    [SerializeField] private Sprite heart70;
    [SerializeField] private Sprite heart60;
    [SerializeField] private Sprite heart50;
    [SerializeField] private Sprite heart40;
    [SerializeField] private Sprite heart30;
    [SerializeField] private Sprite heart20;
    [SerializeField] private Sprite heart10;
    [SerializeField] private Sprite emptyHeart;

    [SerializeField] private Image powers;
    [SerializeField] private Sprite fullPower;
    [SerializeField] private Sprite power75;
    [SerializeField] private Sprite power50;
    [SerializeField] private Sprite power25;
    [SerializeField] private Sprite emptyPower;

    public static Stats Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI textDamage;
    [SerializeField] private TextMeshProUGUI textDefense;
    [SerializeField] private GameObject sonidoMuerte;
    [FormerlySerializedAs("sonidoDaño")] [SerializeField] private GameObject sonidoDanio;

    private bool once = false;

    public int Health => health;
    public int Power { get => power; set => power = value; }

    // Start is called before the first frame update
    void Start() {
        if(Instance == null) {
            Instance = this;
        }

        // Cogemos los datos guardados de las otras escenas
        if (SaveData.GetInt(SaveData.AttackDamageKey) >= 100) {
            this.attackDamage = SaveData.GetInt(SaveData.AttackDamageKey);
        }
        this.defense = SaveData.GetInt(SaveData.DefenseKey);
        // Actualiza los contadores
        this.textDamage.text = "+" + attackDamage.ToString();
        this.textDefense.text = "+" + defense.ToString();
    }

    // Update is called once per frame
    void Update() {
        // Actualiza los contadores
        this.textDamage.text = "+" + attackDamage.ToString();
        this.textDefense.text = "+" + defense.ToString();

        if (health <= 0) {
            gameObject.GetComponent<Animator>().SetBool("die", true);
            gameObject.GetComponentInParent<PlayerController>().markDead();
            mainCamera.SetActive(true);
            stats.SetActive(false);
            if (!once) {
                Instantiate(sonidoMuerte);
                once = true;
            }
        }


        switch (health) {
            case int n when (n >= 200):            hearts.sprite = fullHeart; break;
            case int n when (n >= 190 && n < 200): hearts.sprite = heart190; break;
            case int n when (n >= 180 && n < 190): hearts.sprite = heart180; break;
            case int n when (n >= 170 && n < 180): hearts.sprite = heart170; break;
            case int n when (n >= 160 && n < 170): hearts.sprite = heart160; break;
            case int n when (n >= 150 && n < 160): hearts.sprite = heart150; break;
            case int n when (n >= 140 && n < 150): hearts.sprite = heart140; break;
            case int n when (n >= 130 && n < 140): hearts.sprite = heart130; break;
            case int n when (n >= 120 && n < 130): hearts.sprite = heart120; break;
            case int n when (n >= 110 && n < 120): hearts.sprite = heart110; break;
            case int n when (n >= 100 && n < 110): hearts.sprite = heart100; break;
            case int n when (n >= 90 && n < 100):  hearts.sprite = heart90; break;
            case int n when (n >= 80 && n < 90):   hearts.sprite = heart80; break;
            case int n when (n >= 70 && n <= 80):  hearts.sprite = heart70; break;
            case int n when (n >= 60 && n < 70):   hearts.sprite = heart60; break;
            case int n when (n >= 50 && n < 60):   hearts.sprite = heart50; break;
            case int n when (n >= 40 && n < 50):   hearts.sprite = heart40; break;
            case int n when (n >= 30 && n < 40):   hearts.sprite = heart30; break;
            case int n when (n >= 20 && n < 30):   hearts.sprite = heart20; break;
            case int n when (n >= 10 && n < 20):   hearts.sprite = heart10; break;
            case int n when (n < 10):              hearts.sprite = emptyHeart; break;
        }

        switch (power) {
            case 4: powers.sprite = fullPower; break;
            case 3: powers.sprite = power75; break;
            case 2: powers.sprite = power50; break;
            case 1: powers.sprite = power25; break;
            case 0: powers.sprite = emptyPower; break;
        }

    }

    public void takeDamage(int value) {
        if((value-defense) > 0) {
            this.health -= (value-defense);
        }
        Instantiate(sonidoDanio);
    }

    public void takeTrueDamage(int value) {
        this.health -= value;
    }

    public void takePower(int value) {
        this.power += value;
    }

    public int getPower() {
        return this.power;
    }

    public void setHealth(int value) {
        this.health += value;
        if(this.health >= 200) {
            this.health = 200;
        }
    }

    public void addAttackDamage(int value) {
        this.attackDamage += value;
        SaveData.SetInt(SaveData.AttackDamageKey, attackDamage);
    }

    public int getAttackDamage() {
        return this.attackDamage;
    }

    public void addDefense(int value) {
        this.defense += value;
        SaveData.SetInt(SaveData.DefenseKey, defense);
    }
}

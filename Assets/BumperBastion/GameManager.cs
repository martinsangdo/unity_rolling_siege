using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Slot = AdManager.Placement;

public sealed class GameManager : MonoBehaviour
{
    static string Key => Application.isBatchMode ? "BumperBastion.smoke" : "BumperBastion.v1";
    public BumperUnit unit;
    public Arrow arrow;
    public DropEffect hit, slash, number;
    public AdManager ads;
    public Slider health;
    public Text status, healthText, hint;
    public GameObject backdrop, offer;
    public Button[] deck;
    public Image selection;
    public Button extra, decline, twice, next, upgrade;
    public GameObject victory, defeat;
    public Transform gateLine;
    public Siege Run { get; private set; }
    public Troop Selected { get; private set; }
    public bool Ready => Run.State == Phase.Ready && ads.Pending == Slot.None;
    Progress save;
    SimpleObjectPool<BumperUnit> units;
    SimpleObjectPool<Arrow> arrows;
    SimpleObjectPool<DropEffect> hits, slashes, numbers;
    bool Idle => ads.Pending == Slot.None;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.Portrait;
        save = JsonUtility.FromJson<Progress>(PlayerPrefs.GetString(Key, "{}")) ?? new Progress();
        save.stage = Mathf.Max(1, save.stage);
        Run = new Siege(save.stage);
        units = new SimpleObjectPool<BumperUnit>(unit, 2, transform);
        arrows = new SimpleObjectPool<Arrow>(arrow, 96, transform);
        hits = new SimpleObjectPool<DropEffect>(hit, 48, transform);
        slashes = new SimpleObjectPool<DropEffect>(slash, 4, transform);
        numbers = new SimpleObjectPool<DropEffect>(number, 4, transform);
        ads.Closed += OnClosed;
        for (int i = 0; i < deck.Length; i++)
        {
            Troop type = (Troop)i;
            deck[i].onClick.AddListener(() => { if (Ready && Run.Count(type)>0) Selected = type; });
        }
        extra.onClick.AddListener(() => { if (Run.State == Phase.Offer) ads.Show(Slot.Extra); });
        decline.onClick.AddListener(() => { if (Idle && Run.State == Phase.Offer) Resolve(false); });
        twice.onClick.AddListener(() => { if (Run.CanDouble) ads.Show(Slot.Double); });
        next.onClick.AddListener(() => {
            if (Idle && Finished) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
        upgrade.onClick.AddListener(() => {
            if (!Idle || !Finished || save.gold < 30) return;
            save.gold -= 30;
            save.power++;
            Save();
        });
        Refresh();
    }

    void OnDestroy() => ads.Closed -= OnClosed;
    bool Finished => Run.State == Phase.Victory || Run.State == Phase.Defeat;

    public void Launch(Vector2 origin, Vector2 velocity)
    {
        if (!Ready || !Run.Launch(Selected)) return;
        units.Free().Spawn(this, Selected, origin, velocity, false, 0);
        Refresh();
    }

    public void Split(Troop type, Vector2 point, int combo)
    {
        units.Free().Spawn(this, type, point, new Vector2(-4, 3), true, combo);
    }

    public void Burst(Vector2 point, float side)
    {
        for (int i = -1; i <= 1; i++)
            arrows.Free()?.Fire(point + Vector2.up * (.24f * i), i == 0 ? -side : side);
    }

    public void Impact(Vector2 point) => hits.Free()?.Play(point);
    public void Slam(Troop type, int combo, Vector2 point)
    {
        int damage = Run.Slam(type, combo, save.power);
        slashes.Free()?.Play(point);
        numbers.Free()?.Play(point + Vector2.up * .5f, damage.ToString());
        health.value = Run.HP;
        healthText.text = $"GATE    {Run.HP} / {Run.maxHP}";
    }

    void LateUpdate()
    {
        selection.transform.position = deck[(int)Selected].transform.position;
        if (Run.State != Phase.Falling || units.Busy || arrows.Busy || slashes.Busy || numbers.Busy) return;
        Run.FinishDrop();
        if (Run.State == Phase.Ready && Run.Count(Selected) == 0)
            for (int i = 0; i < 3; i++)
                if (Run.Count((Troop)i) > 0) { Selected = (Troop)i; break; }
        Present();
    }

    void Resolve(bool earned)
    {
        Run.ResolveOffer(earned);
        Selected = Troop.Knight;
        Present();
    }

    void Present()
    {
        if (Finished)
        {
            save.gold += Run.Loot;
            if (Run.State == Phase.Victory) save.stage++;
            Save();
        }
        Refresh();
        if (Finished) ads.Show(Slot.Result);
    }

    void OnClosed(Slot slot, bool earned)
    {
        if (slot == Slot.Extra && earned) Resolve(true);
        if (slot == Slot.Double && earned) { save.gold += Run.DoubleBonus(); Save(); }
        Refresh();
    }

    void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
        Refresh();
    }

    void Refresh()
    {
        health.maxValue = Run.maxHP;
        health.value = Run.HP;
        healthText.text = $"GATE    {Run.HP} / {Run.maxHP}";
        status.text = $"Stage {Run.stage}   Gold {save.gold}   Power {save.power}\n" +
            $"Knight {Run.Count(Troop.Knight)}   Archer {Run.Count(Troop.Archer)}   Worker {Run.Count(Troop.Worker)}   Loot {Run.Loot}";
        for (int i = 0; i < 3; i++) deck[i].interactable = Ready && Run.Count((Troop)i)>0;
        backdrop.SetActive(Finished || Run.State == Phase.Offer);
        offer.SetActive(Run.State == Phase.Offer);
        hint.gameObject.SetActive(Ready);
        extra.gameObject.SetActive(Run.State == Phase.Offer);
        decline.gameObject.SetActive(Run.State == Phase.Offer);
        victory.SetActive(Run.State == Phase.Victory);
        defeat.SetActive(Run.State == Phase.Defeat);
        next.gameObject.SetActive(Finished);
        upgrade.gameObject.SetActive(Finished);
        upgrade.interactable = save.gold >= 30;
        twice.gameObject.SetActive(Run.CanDouble);
    }
}

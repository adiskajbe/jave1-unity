using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MenaxheriLojes : MonoBehaviour
{
    public static MenaxheriLojes Instance { get; private set; }

    [Header("Konfigurimi i Rrjetës (Ndrysho nga Inspector: 2x4 ose 4x4)")]
    public int rreshta = 4;
    public int kolona = 4;
    public float hapesiraX = 2.0f;
    public float hapesiraY = 2.2f;

    [Header("Prefab dhe Imazhet e Kartave")]
    public Karta kartaPrefab;
    public Sprite imazhiPrapa;
    public List<Sprite> imazhetPerpara = new List<Sprite>();

    [Header("Ndërfaqja UI (TextMeshPro)")]
    public TMP_Text tekstiTentativa;
    public GameObject paneliFitores;
    public TMP_Text tekstiFitores;
    public TMP_Text tekstiStatistikat;

    private List<int> listaId = new List<int>();
    private List<Karta> poolKartash = new List<Karta>();
    private Dictionary<string, int> statistikat = new Dictionary<string, int>();

    private Karta kartaEPare = null;
    private Karta kartaEDyte = null;
    private bool dukePritur = false;
    private int piket = 0;
    private int numriCifteve = 0;
    private float kohaFillimit = 0f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        FilloLojen();
    }

    public void FilloLojen()
    {
        StopAllCoroutines();
        dukePritur = false;
        kartaEPare = null;
        kartaEDyte = null;
        piket = 0;
        kohaFillimit = Time.time;

        statistikat["tentativa"] = 0;
        statistikat["gabime"] = 0;
        statistikat["koha_sekonda"] = 0;

        if (paneliFitores != null)
        {
            paneliFitores.SetActive(false);
        }

        int totaliKartave = rreshta * kolona;
        if (totaliKartave % 2 != 0)
        {
            Debug.LogError("Numri total i kartave (rreshta * kolona) duhet të jetë çift!");
            return;
        }

        numriCifteve = totaliKartave / 2;
        if (imazhetPerpara.Count < numriCifteve)
        {
            Debug.LogError($"Duhen të paktën {numriCifteve} imazhe në listën imazhetPerpara!");
            return;
        }

        listaId.Clear();
        for (int id = 0; id < numriCifteve; id++)
        {
            listaId.Add(id);
            listaId.Add(id);
        }

        PerziejFisherYates(listaId);
        GjeneroRrjeten();
        PerditesoTekstinTentativa();
    }

    private void PerziejFisherYates(List<int> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = lista[i];
            lista[i] = lista[j];
            lista[j] = temp;
        }
    }

    private void GjeneroRrjeten()
    {
        float offsetX = (kolona - 1) * hapesiraX / 2f;
        float offsetY = (rreshta - 1) * hapesiraY / 2f;

        int indeksi = 0;
        for (int r = 0; r < rreshta; r++)
        {
            for (int k = 0; k < kolona; k++)
            {
                float posX = k * hapesiraX - offsetX;
                float posY = offsetY - r * hapesiraY;

                Karta karta = MerrKartenNgaPool(indeksi);
                karta.transform.position = new Vector3(posX, posY, 0f);

                int idKartes = listaId[indeksi];
                karta.Konfiguro(idKartes, imazhetPerpara[idKartes], imazhiPrapa);
                indeksi++;
            }
        }

        for (int i = indeksi; i < poolKartash.Count; i++)
        {
            poolKartash[i].gameObject.SetActive(false);
        }
    }

    private Karta MerrKartenNgaPool(int indeksi)
    {
        if (indeksi < poolKartash.Count)
        {
            Karta ekzistuese = poolKartash[indeksi];
            ekzistuese.gameObject.SetActive(true);
            return ekzistuese;
        }

        Karta eRe = Instantiate(kartaPrefab, transform);
        poolKartash.Add(eRe);
        return eRe;
    }

    public void KartaUKlikua(Karta karta)
    {
        if (dukePritur || karta.EshteEHapur || karta.EshteEGjetur)
            return;

        karta.Shfaq();

        if (kartaEPare == null)
        {
            kartaEPare = karta;
            return;
        }

        kartaEDyte = karta;
        statistikat["tentativa"]++;
        PerditesoTekstinTentativa();

        if (kartaEPare.Id == kartaEDyte.Id)
        {
            kartaEPare.ShenoSiTeGjetur();
            kartaEDyte.ShenoSiTeGjetur();
            piket++;

            kartaEPare = null;
            kartaEDyte = null;

            if (piket >= numriCifteve)
            {
                PerfundoLojen();
            }
        }
        else
        {
            statistikat["gabime"]++;
            StartCoroutine(MbyllKartatPasPritjes());
        }
    }

    private IEnumerator MbyllKartatPasPritjes()
    {
        dukePritur = true;
        yield return new WaitForSeconds(0.5f);

        if (kartaEPare != null) kartaEPare.Fshih();
        if (kartaEDyte != null) kartaEDyte.Fshih();

        kartaEPare = null;
        kartaEDyte = null;
        dukePritur = false;
    }

    private void PerditesoTekstinTentativa()
    {
        if (tekstiTentativa != null)
        {
            tekstiTentativa.text = $"Tentativa: {statistikat["tentativa"]}";
        }
    }

    private void PerfundoLojen()
    {
        int kohaPerfundimit = Mathf.RoundToInt(Time.time - kohaFillimit);
        statistikat["koha_sekonda"] = kohaPerfundimit;

        if (paneliFitores != null)
        {
            paneliFitores.SetActive(true);
        }

        if (tekstiFitores != null)
        {
            tekstiFitores.text = "Fitove!";
        }

        if (tekstiStatistikat != null)
        {
            tekstiStatistikat.text =
                $"Tentativa: {statistikat["tentativa"]}\n" +
                $"Gabime: {statistikat["gabime"]}\n" +
                $"Koha e përfundimit: {statistikat["koha_sekonda"]} sekonda";
        }
    }

    public void RinisLojen()
    {
        FilloLojen();
    }
}
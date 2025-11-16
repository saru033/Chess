using UnityEngine;
using UnityEngine.SceneManagement;
public class BaseManager : MonoBehaviour
{
    public static BaseManager Instance;
    public GameObject ColorPnael;

    [SerializeField] private int baseInfo; //0 == 2p , 1 == ai & white , 2 = ai & black
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // 씬 전환 시 유지
    }

    void Update()
    {
        // ESC 키 감지
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (ColorPnael.activeSelf) ColorPnael.SetActive(false);
        }
    }

    public int RetInfo() {
        return baseInfo;
    }

    public void SetInfo(int type) {
        baseInfo = type;
        SceneManager.LoadScene("GameScene");
    }

    public void PanelOn()
    {
        ColorPnael.SetActive(true);
    }
}

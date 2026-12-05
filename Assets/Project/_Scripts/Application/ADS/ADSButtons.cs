using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ADSButtons : MonoBehaviour
{
    [SerializeField] 
    private Button[] buttons;
    [SerializeField] 
    private Button[] easyModeButtons;
    [SerializeField] 
    private Button[] hardModeButtons;
    
    public bool isAdsNow
    {
        get
        {
#if IS_YANDEX
            return FirYG2Service.instance.IsNowAdsShow;
#elif IS_GAMEMONETIZE
            return GameMonetize.Instance.IsNowAdsShow;
#elif IS_MIRRA
            return MirraService.Instance.IsNowAdsShow;
#else
            return false;
#endif
        }
    }

#if IS_YANDEX
    public void Initialize(bool isHardMode)
    {
        if(FirYG2Service.instance == null)
            return;
        
        var list = new List<Button>();
        list.AddRange(buttons);
        list.AddRange(isHardMode ? hardModeButtons : easyModeButtons);
        Button[] adsButtons = list.ToArray();
        
        FirYG2Service.instance.SetButtons(adsButtons);
    }
#elif IS_GAMEMONETIZE
    public void Initialize(bool isHardMode)
    {
        if(GameMonetize.Instance == null)
            return;

        var list = new List<Button>();
        list.AddRange(buttons);
        list.AddRange(isHardMode ? hardModeButtons : easyModeButtons);
        Button[] adsButtons = list.ToArray();

        GameMonetize.Instance.SetButtons(adsButtons);
    }
#elif IS_MIRRA
    public void Initialize(bool isHardMode)
    {
        if(MirraService.Instance == null)
            return;

        var list = new List<Button>();
        list.AddRange(buttons);
        list.AddRange(isHardMode ? hardModeButtons : easyModeButtons);
        Button[] adsButtons = list.ToArray();

        MirraService.Instance.SetButtons(adsButtons);
    }
#else
    public void Initialize(bool isHardMode)
    {
        enabled = false;
        Destroy(gameObject);
    }
#endif
}

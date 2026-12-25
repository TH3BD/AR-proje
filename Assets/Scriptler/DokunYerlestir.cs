using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;          // Dokunmayı okumak için
using UnityEngine.XR.ARFoundation;      // AR bileşenleri
using UnityEngine.XR.ARSubsystems;      // Yüzey türleri

// Bu kod XR Origin'e eklenir ve oradaki AR Raycast Manager'ı kullanır.
[RequireComponent(typeof(ARRaycastManager))]
public class DokunYerlestir : MonoBehaviour
{
    // Inspector'da görünen kutu: buraya Kup prefab'ını sürükleyeceğiz.
    [SerializeField] private GameObject yerlestirilecekNesne;

    private ARRaycastManager raycastManager;
    private static readonly List<ARRaycastHit> isabetler = new List<ARRaycastHit>();

    // Uygulama açılırken bir kez çalışır.
    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    // Her karede (saniyede ~30-60 kez) çalışır.
    void Update()
    {
        // 1) Dokunmatik ekran yoksa (ör. bilgisayarda) hiçbir şey yapma.
        Touchscreen ekran = Touchscreen.current;
        if (ekran == null) return;

        // 2) Ekrana bu karede yeni dokunulmadıysa çık.
        if (!ekran.primaryTouch.press.wasPressedThisFrame) return;

        // 3) Dokunulan noktanın ekrandaki konumunu al.
        Vector2 dokunmaNoktasi = ekran.primaryTouch.position.ReadValue();

        // 4) O noktadan gerçek dünyaya ışın gönder; algılanan bir yüzeye çarptı mı?
        if (raycastManager.Raycast(dokunmaNoktasi, isabetler, TrackableType.PlaneWithinPolygon))
        {
            // 5) İlk çarptığı yerin konum ve yönü.
            Pose poz = isabetler[0].pose;

            // 6) Nesne yüzeye gömülmesin diye boyunun yarısı kadar yukarı kaldır.
            float yariBoy = yerlestirilecekNesne.transform.localScale.y / 2f;
            Vector3 konum = poz.position + Vector3.up * yariBoy;

            // 7) Nesnenin bir kopyasını o konuma koy.
            Instantiate(yerlestirilecekNesne, konum, poz.rotation);
        }
    }
}
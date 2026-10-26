using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraSwitch : MonoBehaviour
{
    [Header("Cámaras")]
    public Camera mainCamera;
    public Camera secondaryCamera;

    [Header("Botones")]
    public Button switchCameraButton;
    public Button movePositionButton;

    [Header("Dirección")]
    public TMP_Text directionText;

    [Header("Marcadores")]
    public Transform markerSouth;
    public Transform markerEast;
    public Transform markerNorth;
    public Transform markerWest;

    private Transform[] cameraMarkers;
    private string[] directionNames =
    {
        "South",
        "East",
        "North",
        "West"
    };

    private int currentMarkerIndex = 0;


    void Start()
    {
        // Organiza los marcadores en sentido antihorario.
        cameraMarkers = new Transform[]
        {
            markerSouth,
            markerEast,
            markerNorth,
            markerWest
        };

        // Configura los botones.
        if ( switchCameraButton != null )
        {
            switchCameraButton.onClick.AddListener(SwitchCamera);
        }

        if ( movePositionButton != null )
        {
            movePositionButton.onClick.AddListener(MoveCameraToNextMarker);
        }

        // Valida las referencias necesarias.
        if ( mainCamera == null || secondaryCamera == null )
        {
            Debug.LogError("CameraSwitch: faltan referencias a las cámaras.");
            return;
        }

        if ( !AreMarkersValid() )
        {
            Debug.LogError("CameraSwitch: uno o más marcadores no están asignados.");
            return;
        }

        // Posiciona inicialmente la cámara secundaria en SOUTH.
        currentMarkerIndex = 0;
        SetSecondaryCameraPosition();

        // Establece el estado inicial de las cámaras y los botones.
        UpdateCameraState();
    }


    void SwitchCamera()
    {
        if ( mainCamera == null || secondaryCamera == null )
        {
            return;
        }

        bool useSecondaryCamera = !secondaryCamera.enabled;

        mainCamera.enabled = !useSecondaryCamera;
        secondaryCamera.enabled = useSecondaryCamera;

        UpdateCameraState();
    }


    void MoveCameraToNextMarker()
    {
        if ( secondaryCamera == null || !secondaryCamera.enabled )
        {
            return;
        }

        if ( !AreMarkersValid() )
        {
            return;
        }

        // Avanza al siguiente marcador.
        currentMarkerIndex = ( currentMarkerIndex + 1 ) % cameraMarkers.Length;

        SetSecondaryCameraPosition();
    }


    void SetSecondaryCameraPosition()
    {
        Transform currentMarker = cameraMarkers[currentMarkerIndex];

        // Actualiza la posición y rotación de la cámara secundaria.
        secondaryCamera.transform.position = currentMarker.position;
        secondaryCamera.transform.rotation = currentMarker.rotation;

        // Actualiza el texto con la dirección actual.
        if ( directionText != null )
        {
            directionText.text = directionNames[currentMarkerIndex];
        }
    }


    void UpdateCameraState()
    {
        if ( mainCamera == null || secondaryCamera == null )
        {
            return;
        }

        bool useSecondaryCamera = secondaryCamera.enabled;

        // Muestra el BOTÓN de movimiento únicamente
        // cuando la cámara secundaria esté activa.
        if ( movePositionButton != null )
        {
            movePositionButton.gameObject.SetActive(useSecondaryCamera);
        }

        // Muestra la DIRECCIÓN únicamente cuando
        // la cámara secundaria esté activa.
        if ( directionText != null )
        {
            directionText.gameObject.SetActive(useSecondaryCamera);
        }
    }


    bool AreMarkersValid()
    {
        if ( cameraMarkers == null || cameraMarkers.Length != 4 )
        {
            return false;
        }

        foreach ( Transform marker in cameraMarkers )
        {
            if ( marker == null )
            {
                return false;
            }
        }

        return true;
    }


    void OnDestroy()
    {
        // Evitar conservar suscripciones innecesarias.
        if ( switchCameraButton != null )
        {
            switchCameraButton.onClick.RemoveListener(SwitchCamera);
        }

        if ( movePositionButton != null )
        {
            movePositionButton.onClick.RemoveListener(MoveCameraToNextMarker);
        }
    }
}

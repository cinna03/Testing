using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlacementManager : MonoBehaviour
{
    [Header("AR References")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;

    [Header("Placement")]
    [SerializeField] private GameObject gameWorldPrefab;

    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject spawnedGameWorld;
    private bool hasPlacedWorld;

    public bool HasPlacedWorld => hasPlacedWorld;
    public Transform GameWorldTransform => spawnedGameWorld != null ? spawnedGameWorld.transform : null;

    private void Update()
    {
        if (hasPlacedWorld)
            return;

        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.CurrentState != GameState.Start)
            return;

        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        if (IsTouchOverUI(touch))
            return;

        TryPlaceWorld(touch.position);
    }

    private bool IsTouchOverUI(Touch touch)
    {
        if (EventSystem.current == null)
            return false;

        return EventSystem.current.IsPointerOverGameObject(touch.fingerId);
    }

    private void TryPlaceWorld(Vector2 screenPosition)
    {
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            spawnedGameWorld = Instantiate(gameWorldPrefab, hitPose.position, hitPose.rotation);
            hasPlacedWorld = true;

            DisablePlaneVisuals();

            GameManager.Instance.SetGameWorld(spawnedGameWorld.transform);
            UIManager.Instance.ShowStartPanel();
        }
    }

    private void DisablePlaneVisuals()
    {
        if (planeManager == null)
            return;

        foreach (ARPlane plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }

        planeManager.enabled = false;
    }

    public void ResetPlacement()
    {
        if (spawnedGameWorld != null)
        {
            Destroy(spawnedGameWorld);
        }

        spawnedGameWorld = null;
        hasPlacedWorld = false;

        if (planeManager != null)
        {
            planeManager.enabled = true;
        }
    }
}

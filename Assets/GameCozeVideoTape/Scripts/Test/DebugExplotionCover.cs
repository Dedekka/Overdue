using UnityEngine;
using UnityEngine.InputSystem;

public class DebugExplotionCover : MonoBehaviour
{
    // мне нужно брать точку куда смотрит игрок при нажатии на Alt + Middle button
    // в точке через оверлап создовать сферу все кассеты что в неё попали должны
    // выключать кинематику и применять силу от точки эпицентра в направлении кассеты 
    [Header("Search")]
    [SerializeField] private float _rangeOverlap;
    [SerializeField] private LayerMask _mask;
    [Header("ValueCasset")]
    [SerializeField] private int _countItem;

    [Header("Explotion")]
    [SerializeField] private LayerMask _maskExplotion;
    [SerializeField] private float _maxDistanceRay;
    [SerializeField] private float _forceExplotion;

    private bool isMerge;
    private Camera _camera;
    private Collider[] _colliders;
    private Rigidbody[] _rigidbody;



    private void Awake()
    {
        _camera = Camera.main;
        _colliders = new Collider[_countItem];
        _rigidbody = new Rigidbody[_countItem];
        isMerge = true;
    }

    private void Update()
    {
        if (Mouse.current.backButton.wasPressedThisFrame)
        {
            isMerge = !isMerge;
        }

        if (!Keyboard.current.spaceKey.isPressed) { return; }

        if (Mouse.current.middleButton.wasPressedThisFrame)
        {
            if (GetPoint(out RaycastHit hit))
            {
                int count = FindItem(hit);
                int countRigidbody = GetCassete(count);
                Debug.Log($"DebugExplotionCover - GetCassete, countRigidbody:{countRigidbody}");
                FindRigidbody(count, hit);
            }
        }
    }

    //private void OnDrawGizmos()
    //{
    //    if (GetPoint(out RaycastHit hit))
    //    {
    //        Gizmos.color = Color.yellow;
    //        Gizmos.DrawSphere(hit.point, _rangeOverlap);
    //    }
    //}

    private bool GetPoint(out RaycastHit hit)
    {
        Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);
        return Physics.Raycast(ray, out hit, _maxDistanceRay, _mask);
    }

    private int FindItem(RaycastHit hit)
    {
        Vector3 point = hit.point;

        int count = Physics.OverlapSphereNonAlloc(point, _rangeOverlap, _colliders, _maskExplotion);

        return count;
    }

    private int GetCassete(int count)
    {
        int countRigidbody = 0;
        for (int i = 0; i < count; i++)
        {
            if (_colliders[i].TryGetComponent<Rigidbody>(out Rigidbody component))
            {
                _rigidbody[i] = component;
                countRigidbody++;
            }
        }
        return countRigidbody;
    }

    private void FindRigidbody(int count, RaycastHit hit)
    {
        Rigidbody tempRigidbody;
        for (int i = 0; i < count; i++)
        {
            tempRigidbody = _rigidbody[i];
            if (tempRigidbody == null) { continue; }

            tempRigidbody.isKinematic = false;
            tempRigidbody.useGravity = true;

            Vector3 Direction = GetDirection(tempRigidbody.transform.position, hit.point);

            Explotion(tempRigidbody, Direction);
        }
    }

    private Vector3 GetDirection(Vector3 transform, Vector3 point)
    {
        Vector3 Direction = point - transform;
        if (isMerge)
        {
            Direction = point - transform;
        }
        else
        {
            Direction = transform - point;
        }
        return Direction.normalized;
    }

    private void Explotion(Rigidbody rigidbody, Vector3 Direction)
    {
        rigidbody.AddForce(Direction * _forceExplotion, ForceMode.VelocityChange);
    }
}

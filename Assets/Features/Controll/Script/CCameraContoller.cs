using Cysharp.Threading.Tasks;
using System.Threading;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CCameraContoller : CSingleton<CCameraContoller>
{
	#region inspector
	[SerializeField] private CinemachineCamera _camera;
	[SerializeField] private float _senstivity = 1.0f;
	[SerializeField] private float _penArea = 1.0f;
    [SerializeField] private float _minX;
    [SerializeField] private float _maxX;
    [SerializeField] private CBackgroundController _bgController;
    [SerializeField] private Slider _mapCamraSlider;
    #endregion

    #region private var
    private readonly string _mousePositionActionName = "MousePosition";

    private CInputVectorActionData _mousePositionAction;
    private Vector3 _lastCameraPos;
    //private bool _isBinded = false;
    #endregion

    private void Start()
    {
        if (_camera == null)
        {
            Debug.LogWarning("Camera is not assigned in the inspector.");
        }

        if (CInputDispatcher.Instance.InputActionMap.TryGetValue(_mousePositionActionName, out CInputActionData mousePositionAction))
        {
            if (mousePositionAction is CInputVectorActionData vectorAction)
            {
                _mousePositionAction = vectorAction;
            }

            else
            {
                Debug.LogWarning($"Mouse position action '{_mousePositionActionName}' is not of type CInputVectorActionData.");
                enabled = false;
                return;
            }
        }

        else
        {
            Debug.LogWarning($"Mouse position action '{_mousePositionActionName}' not found in InputActionMap.");
            enabled = false;
            return;
        }

        if(_bgController == null)
        {
            Debug.LogWarning("_bgController is not assigned.");
        }

        if (_mapCamraSlider == null)
        {
            Debug.LogWarning("_mapCamraSlider is not assigned.");
        }

        else
        {
            _mapCamraSlider.minValue = _minX;

            _mapCamraSlider.maxValue = _maxX;

            _mapCamraSlider.SetValueWithoutNotify(_camera.transform.position.x);
        }

        _lastCameraPos = _camera.transform.position;
        //BindAction();

    }

    /*
    private void OnEnable()
    {
        BindAction();
    }

    private void OnDisable()
    {
        UnbindAction();
    }

    private void OnDestroy()
    {
        UnbindAction();
    }

    private void BindAction()
    {
        if (_isBinded)
        {
            return;
        }

        if (_mousePositionAction == null)
        {
            return;
        }

        _mousePositionAction.OnPerformedAction += OnMousePosPerfomed;

        _isBinded = true;
    }

    private void UnbindAction()
    {
        if (!_isBinded)
        {
            return;
        }

        if (_mousePositionAction == null)
        {
            Debug.LogError("Mouse click action is not assigned.");
            return;
        }

        _mousePositionAction.OnPerformedAction -= OnMousePosPerfomed;

        _isBinded = false;
    }

    private void OnMousePosPerfomed(InputAction.CallbackContext context)
    {
        Vector2 mousePos = context.ReadValue<Vector2>();
        Debug.Log(mousePos);
    }
    */

    private void Update()
    {

        Vector2 mousePos = _mousePositionAction.Value;
        Vector3 pos = _camera.transform.position;

        /*
        if (_lastCameraPos != pos)
        {
            float moveAmount = pos.x  - _lastCameraPos.x;
            _bgController.OnCameraMove(moveAmount);
            _mapCamraSlider.SetValueWithoutNotify(_camera.transform.position.x);
            Debug.Log(moveAmount);
        }
        */

        if(mousePos.x >= Screen.width - _penArea)
        {
            pos.x += _senstivity * Time.unscaledDeltaTime;
        }

        else if (mousePos.x <= _penArea)
        {
            pos.x -= _senstivity * Time.unscaledDeltaTime;
        }

        pos.x = Mathf.Clamp(pos.x, _minX, _maxX);

        if (pos != _camera.transform.position)
        {
            float moveAmount = pos.x - _camera.transform.position.x;
            _camera.transform.position = pos;
            _bgController.OnCameraMove(moveAmount);
            _mapCamraSlider.SetValueWithoutNotify(_camera.transform.position.x);
            _lastCameraPos = pos;
        }


    }

    private void LateUpdate()
    {
        
        Vector3 pos = _camera.transform.position;
        /*
        */
        if (_lastCameraPos != pos)
        {
            float moveAmount = pos.x  - _lastCameraPos.x;
            _bgController.OnCameraMove(moveAmount);
            _mapCamraSlider.SetValueWithoutNotify(_camera.transform.position.x);
            Debug.Log(moveAmount);
        }
        _lastCameraPos = pos;
    }

    public static void ShakeCamera(CinemachineImpulseSource impulseSource, float force)
    {
        impulseSource.GenerateImpulseWithForce(force);
    }

    private void OnApplicationPause(bool pause)
    {
        if (!pause)
        {
            _bgController.OnCameraMove(10);
            _bgController.OnCameraMove(-10);
        }
    }

    public void OnCamSliderChanged(float value)
    {
        float moveAmount = value - _camera.transform.position.x;

        _camera.transform.position = new Vector3(value, _camera.transform.position.y, _camera.transform.position.z);
        
        //_bgController.OnCameraMove(moveAmount);
    }

}

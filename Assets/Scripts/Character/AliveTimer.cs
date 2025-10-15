using UnityEngine;

public class AliveTimer : MonoBehaviour
{
    [SerializeField] private float _remainingTime;

    public float RemainingTime {
        get {
            return _remainingTime;
        }

        set {
            _remainingTime = value;
        }
    }

    void Update() {
        _remainingTime = _remainingTime - Time.deltaTime;
        if(_remainingTime <= 0) {
            gameObject.SetActive(false);
        }
    }
}

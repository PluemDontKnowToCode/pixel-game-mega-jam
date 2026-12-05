using Unity.Mathematics;
using UnityEngine;

public class Stat
{
    private float _stat;
    private float _maxStat;
    
    public Stat(float value)
    {
        _maxStat = value;
        _stat = value;
    }

    public float CurrentStat => _stat;
    public float MaxStat => _maxStat;
    public void UpdateStat(float value)
    {
        float newValue = _stat + value;
        if(newValue > _maxStat)
        {
            _stat = _maxStat;
        }
        else if(newValue <= 0)
        {
            _stat = 0;
        }
        else
        {
            _stat = newValue;
        }
    }
    public void SetStat(float newValue)
    {
        if(newValue > _maxStat)
        {
            _stat = _maxStat;
        }
        else if(newValue < 0)
        {
            _stat = 0;
        }
        else
        {
            _stat = newValue;
        }
    }

}

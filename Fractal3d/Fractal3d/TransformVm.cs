namespace Fractal3d;

using BasicWpfLibrary;
using ImageCalculator;
using System;
using System.Threading.Tasks;

public class TransformVm : ViewModelBase
{
    private readonly FractalParams _fractalParams;
    private readonly Func<FractalParams, bool, Task> _onParamsChanged;

    public TransformVm(FractalParams fractalParams, Func<FractalParams, bool, Task> onParamsChanged)
    {
        _fractalParams = fractalParams;
        _onParamsChanged = onParamsChanged;
    }

    public float TranslateX
    {
        get => _fractalParams.TransformParams.TranslateX;
        set
        {
            _fractalParams.TransformParams.TranslateX = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float TranslateY
    {
        get => _fractalParams.TransformParams.TranslateY;
        set
        {
            _fractalParams.TransformParams.TranslateY = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float TranslateZ
    {
        get => _fractalParams.TransformParams.TranslateZ;
        set
        {
            _fractalParams.TransformParams.TranslateZ = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float RotateX
    {
        get => _fractalParams.TransformParams.RotateX;
        set
        {
            _fractalParams.TransformParams.RotateX = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float RotateY
    {
        get => _fractalParams.TransformParams.RotateY;
        set
        {
            _fractalParams.TransformParams.RotateY = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float RotateZ
    {
        get => _fractalParams.TransformParams.RotateZ;
        set
        {
            _fractalParams.TransformParams.RotateZ = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float ScaleX
    {
        get => _fractalParams.TransformParams.ScaleX;
        set
        {
            _fractalParams.TransformParams.ScaleX = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float ScaleY
    {
        get => _fractalParams.TransformParams.ScaleY;
        set
        {
            _fractalParams.TransformParams.ScaleY = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }

    public float ScaleZ
    {
        get => _fractalParams.TransformParams.ScaleZ;
        set
        {
            _fractalParams.TransformParams.ScaleZ = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, true);
        }
    }
}


namespace Fractal3d;

using BasicWpfLibrary;
using ImageCalculator;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

public class ParameterVm : ViewModelBase
{

#region fields
    private FractalParams _fractalParams;
    private readonly Func<FractalParams, bool, Task> _onParamsChanged;
    private ObservableCollection<QuaternionEquationType> _allowedQuatEquations;
    private Visibility _quatEquationVisibility = Visibility.Collapsed;
    private Visibility _constC_Visibility = Visibility.Collapsed;
    private Visibility _shaderSceneTypeVisibility = Visibility.Collapsed;
    private Visibility _rayTraceFieldVisibility = Visibility.Collapsed;
    private Visibility _escapeThresholdVisibility = Visibility.Collapsed;
    private Visibility _lightingOnZeroIndexVisibility = Visibility.Collapsed;
    private Visibility _ifsVisibility = Visibility.Collapsed;
    private Visibility _backgroundVisibility = Visibility.Collapsed;
    private Visibility _bailoutVisibility = Visibility.Collapsed;
    private Visibility _ifsCenterVisibility = Visibility.Collapsed;
    private Visibility _iterationVisibility = Visibility.Collapsed;
    private Visibility _lSystemVisibility = Visibility.Collapsed;
    private ObservableCollection<ShaderType> _allowedShaderTypes;
    private List<ShaderSceneType> _allowedSceneType;
    private ObservableCollection<IfsEquationType> _allowedIfsEquationTypes;
    private bool _isCraneShader = false;
    private TransformVm2 _transformVm1;
    private TransformVm2 _transformVm2;
    private ObservableCollection<BranchVm> _lSystemBranches;
    private readonly RelayCommand _normalizeIfsC_Command;
    public ICommand NormalizeIfsCCommand => _normalizeIfsC_Command;
    public ICommand DefaultFieldsCommand => new RelayCommand(_ => DefaultFields());
    #endregion // fields

    // When parameters change internally because the VM is being constructed we don't what to trigger an auto calculation, so we use this flag to suppress it.
    private bool _suppressAutoCalculation = false;

    #region construction

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public ParameterVm(FractalParams fractalParams, Func<FractalParams, bool, Task> paramsChanged)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    {
        _suppressAutoCalculation = true;
        _fractalParams = fractalParams;
        _onParamsChanged = paramsChanged;
        IsVisibleChangedCommand = new RelayCommand(param => ExecuteIsVisibleChangedCommand(param is DependencyPropertyChangedEventArgs args ? args : default));

        AllowedShaderTypes = new ObservableCollection<ShaderType>
        {
            ShaderType.FractalShader, ShaderType.CraneShader, ShaderType.CranePixel, ShaderType.CraneRaymarch, ShaderType.ShapeShader, ShaderType.LSystemShader,
            ShaderType.ShadertoyShader, ShaderType.IFSShader
        };  

        AllowedSceneTypes = new List<ShaderSceneType>
        {
            ShaderSceneType.Sphere, ShaderSceneType.Box, ShaderSceneType.Torus, ShaderSceneType.Capsule, ShaderSceneType.Composite
        };

        SelectedShaderType = _fractalParams.ShaderType;
        SelectedQuatEquationType = _fractalParams.QuatEquation;
        SelectedSceneType = _fractalParams.SceneType;
        AimToOrigin = _fractalParams.AimToOrigin;
        UpdateQuatEquationAndShaderSceneTypeVisibility();
        Transform1 = new TransformVm2(_fractalParams, _fractalParams.IfsTransform1, _onParamsChanged);
        Transform2 = new TransformVm2(_fractalParams, _fractalParams.IfsTransform2, _onParamsChanged);
        SelectedIfsEquationType = _fractalParams.IfsEquation;
        AllowedIfsEquationTypes = new ObservableCollection<IfsEquationType>
        {
            IfsEquationType.Standard, IfsEquationType.StandardNoBailout, IfsEquationType.Knighty, IfsEquationType.KnightyNoBailout, 
            IfsEquationType.Knighty2ndTetrahedral, IfsEquationType.KnightyFullTetrahedral, IfsEquationType.Test
        };
        _normalizeIfsC_Command = new RelayCommand(_ => NormalizeIfsC());

        WrapBranches();
        AddBranchCommand = new RelayCommand(_ => AddBranch());
        DeleteRowCommand = new RelayCommand<BranchVm>(DeleteRow);
        _suppressAutoCalculation = false;
    }

#endregion // construction

#region properties

    public RelayCommand IsVisibleChangedCommand { get; }

    public int ImageWidth
    { 
        get => _fractalParams.ImageSize.Width;
        set 
        {
            var size = _fractalParams.ImageSize;
            size.Width = value;
            _fractalParams.ImageSize = size;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int ImageHeight
    {
        get => _fractalParams.ImageSize.Height;
        set
        {
            var size = _fractalParams.ImageSize;
            size.Height= value;
            _fractalParams.ImageSize = size;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int DisplayWidth
    {
        get => _fractalParams.DisplaySize.Width;
        set
        {
            var size = _fractalParams.DisplaySize;
            size.Width = value;
            _fractalParams.DisplaySize = size;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int DisplayHeight
    {
        get => _fractalParams.DisplaySize.Height;
        set
        {
            var size = _fractalParams.DisplaySize;
            size.Height = value;
            _fractalParams.DisplaySize = size;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float FromX
    {
        get => (float)Math.Round(_fractalParams.FromX,5,MidpointRounding.AwayFromZero);
        set
        {
            if(value > ToX)
            {
                var from = ToX;
                ToX = value;
                _fractalParams.FromX = from;
            }
            else
            {
                _fractalParams.FromX = value;
            }
            
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float ToX
    {
        get => (float)Math.Round(_fractalParams.ToX, 5, MidpointRounding.AwayFromZero);
        set
        {
            if (value < FromX)
            {
                var to = FromX;
                FromX = value;
                _fractalParams.ToX = to;
            }
            else
            {
                _fractalParams.ToX = value;
            }
            
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float FromY
    {
        get => (float)Math.Round(_fractalParams.FromY, 5, MidpointRounding.AwayFromZero);
        set
        {
            if (value > ToY)
            {
                var from = ToY;
                ToY = value;
                _fractalParams.FromY = from;
            }
            else
            {
                _fractalParams.FromY = value;
            }

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float ToY
    {
        get => (float)Math.Round(_fractalParams.ToY, 5, MidpointRounding.AwayFromZero);
        set
        {
            if (value < FromY)
            {
                var to = FromY;
                FromY = value;
                _fractalParams.ToY = to;
            }
            else
            {
                _fractalParams.ToY = value;
            }

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float FromZ
    {
        get => _fractalParams.FromZ;
        set
        {
            if (value > ToZ)
            {
                var from = ToZ;
                ToZ = value;
                _fractalParams.FromZ = from;
            }
            else
            {
                _fractalParams.FromZ = value;
            }

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float ToZ
    {
        get => _fractalParams.ToZ;
        set
        {
            if (value < FromZ)
            {
                var to = FromZ;
                FromZ = value;
                _fractalParams.ToZ = to;
            }
            else
            {
                _fractalParams.ToZ = value;
            }

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float Bailout
    {
        get => _fractalParams.Bailout;
        set
        {
            _fractalParams.Bailout = value;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int Iterations
    {
        get => _fractalParams.Iterations;
        set
        {
            _fractalParams.Iterations = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float Cw
    {
        get => _fractalParams.C4.W;
        set
        {
            if (Math.Abs(value - _fractalParams.C4.W) < ParameterConstants.FloatTolerance)
                return;

            var c4 = _fractalParams.C4;
            c4.W = value;
            _fractalParams.C4 = c4;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float Cx
    {
        get => _fractalParams.C4.X;
        set
        {
            if (Math.Abs(value - _fractalParams.C4.X) < ParameterConstants.FloatTolerance)
                return;

            var c4 = _fractalParams.C4;
            c4.X = value;
            _fractalParams.C4 = c4;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float Cy
    {
        get => _fractalParams.C4.Y;
        set
        {
            if (Math.Abs(value - _fractalParams.C4.Y) < ParameterConstants.FloatTolerance)
                return;

            var c4 = _fractalParams.C4;
            c4.Y = value;
            _fractalParams.C4 = c4;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float Cz
    {
        get => _fractalParams.C4.Z;
        set
        {
            if (Math.Abs(value - _fractalParams.C4.Z) < ParameterConstants.FloatTolerance)
                return;

            var c4 = _fractalParams.C4;
            c4.Z = value;
            _fractalParams.C4 = c4;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int MaxRaySteps
    {
        get => _fractalParams.MaxRaySteps;
        set
        {
            _fractalParams.MaxRaySteps = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float MinRayDistance
    {
        get => _fractalParams.MinRayDistance;
        set
        {
            _fractalParams.MinRayDistance = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float Distance
    {
        get => _fractalParams.Distance;
        set
        {
            _fractalParams.Distance = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float MaxDistance
    {
        get => _fractalParams.MaxDistance;
        set
        {
            _fractalParams.MaxDistance = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float StepDivisor
    {
        get => _fractalParams.StepDivisor;
        set
        {
            _fractalParams.StepDivisor = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public ObservableCollection<QuaternionEquationType> AllowedQuatEquations
    {
        get => _allowedQuatEquations;
        set => SetProperty(ref _allowedQuatEquations, value);
    }

    public bool AimToOrigin
    {
        get => _fractalParams.AimToOrigin;
        set
        {
            if (value == _fractalParams.AimToOrigin)
                return;
            _fractalParams.AimToOrigin = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public ObservableCollection<ShaderType> AllowedShaderTypes  
    {
        get => _allowedShaderTypes;
        set => SetProperty(ref _allowedShaderTypes, value);
    }

    public ShaderType SelectedShaderType
    {
        get => _fractalParams.ShaderType;
        set
        {             
            if (value == _fractalParams.ShaderType)
                return;

            // This updates the default parameters if needed and sets the ShaderType in _fractalParams
            UpdateDefaultParametersWhenShaderTypeChanges(_fractalParams.ShaderType, value);
            OnPropertyChanged(String.Empty);
            UpdateQuatEquationAndShaderSceneTypeVisibility();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public List<ShaderSceneType> AllowedSceneTypes
    {
        get => _allowedSceneType;
        set => SetProperty(ref _allowedSceneType, value);
    }

    public ShaderSceneType SelectedSceneType
    {
        get => _fractalParams.SceneType;
        set
        {
            if (value == _fractalParams.SceneType)
                return;
            _fractalParams.SceneType = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float DistanceScale
    {
        get => _fractalParams.DistanceScale;
        set
        {
            _fractalParams.DistanceScale = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float ColorBase
    {
        get => _fractalParams.ColorBase;
        set
        {
            _fractalParams.ColorBase = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public bool RenderShadows
    {
        get => _fractalParams.RenderShadows;
        set
        {
            if(value == _fractalParams.RenderShadows)
                return;
            _fractalParams.RenderShadows = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float EscapeThreshold
    {
        get => _fractalParams.EscapeThreshold;
        set
        {
            _fractalParams.EscapeThreshold = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int BackgroundColorA
    {
        get => _fractalParams.BackgroundColor.A;
        set
        {
            if(value < 0 || value > 255)
                return;

            var bValue = (byte)value;
            if (bValue == _fractalParams.BackgroundColor.A)
                return;
            _fractalParams.BackgroundColor = Color.FromArgb(bValue, _fractalParams.BackgroundColor.R, _fractalParams.BackgroundColor.G, _fractalParams.BackgroundColor.B);
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int BackgroundColorR
    {
        get => _fractalParams.BackgroundColor.R;
        set
        {
            if(value < 0 || value > 255)
                return;
            var bValue = (byte)value;
            if(bValue == _fractalParams.BackgroundColor.R)
                return;
            _fractalParams.BackgroundColor = Color.FromArgb(_fractalParams.BackgroundColor.A, bValue, _fractalParams.BackgroundColor.G, _fractalParams.BackgroundColor.B);
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int BackgroundColorG
    {
        get => _fractalParams.BackgroundColor.G;
        set
        {
            if(value < 0 || value > 255)
                return;
            var bValue = (byte)value;
            if(bValue == _fractalParams.BackgroundColor.G)
                return;
            _fractalParams.BackgroundColor = Color.FromArgb(_fractalParams.BackgroundColor.A, _fractalParams.BackgroundColor.R, bValue, _fractalParams.BackgroundColor.B);
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public int BackgroundColorB
    {
        get => _fractalParams.BackgroundColor.B;
        set
        {
            if(value < 0 || value > 255)
                return;
            var bValue = (byte)value;
            if(bValue == _fractalParams.BackgroundColor.B)
                return;
            _fractalParams.BackgroundColor = Color.FromArgb(_fractalParams.BackgroundColor.A, _fractalParams.BackgroundColor.R, _fractalParams.BackgroundColor.G, bValue);
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public bool IsCraneShader
    {
        get => _isCraneShader;
        set
        {
            _isCraneShader = value;
            OnPropertyChanged();
        }

    }

    public bool LightingOnZeroIndex
    {
        get => _fractalParams.LightingOnZeroIndex;
        set
        {
            if (value == _fractalParams.LightingOnZeroIndex)
                return;
            _fractalParams.LightingOnZeroIndex = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float MinStretchDistance
    {
        get => _fractalParams.MinStretchDistance;
        set
        {
            if(value > MaxStretchDistance)
            {
                var max = MaxStretchDistance;
                MaxStretchDistance = value;
                _fractalParams.MinStretchDistance = max;
            }
            else
                _fractalParams.MinStretchDistance = value;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float MaxStretchDistance
    {
        get => _fractalParams.MaxStretchDistance;
        set
        {
            if (value < MinStretchDistance)
            {
                var min = MinStretchDistance;
                MinStretchDistance = value;
                _fractalParams.MaxStretchDistance = min;
            }
            else
                _fractalParams.MaxStretchDistance = value;

            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation  );
        }
    }

    public QuaternionEquationType SelectedQuatEquationType
    {
        get => _fractalParams.QuatEquation;
        set
        {
            if (value == _fractalParams.QuatEquation)
                return;
            _fractalParams.QuatEquation = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float LSystemRadius
    {
        get => _fractalParams.LSystemRadius;
        set
        {
            _fractalParams.LSystemRadius = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float LSystemRadiusAttenuation
    {
        get => _fractalParams.LSystemRadiusAttenuation;
        set
        {
            _fractalParams.LSystemRadiusAttenuation = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public ObservableCollection<IfsEquationType> AllowedIfsEquationTypes
    {
        get => _allowedIfsEquationTypes;
        set => SetProperty(ref _allowedIfsEquationTypes, value);
    }

    public IfsEquationType SelectedIfsEquationType
    {
        get => _fractalParams.IfsEquation;
        set
        {
            if (value == _fractalParams.IfsEquation)
                return;
            _fractalParams.IfsEquation = value;
            OnPropertyChanged();
            UpdateQuatEquationAndShaderSceneTypeVisibility();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float IfsScale
    {
        get => _fractalParams.IfsScale;
        set
        {
            _fractalParams.IfsScale = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public bool IfsAbs
    {
        get => _fractalParams.IfsAbs;
        set
        {
            if (value == _fractalParams.IfsAbs)
                return;
            _fractalParams.IfsAbs = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public TransformVm2 Transform1
    {
        get => _transformVm1;
        set => SetProperty(ref _transformVm1, value);
    }

    public TransformVm2 Transform2
    {
        get => _transformVm2;
        set => SetProperty(ref _transformVm2, value);
    }

    public float IfsCx
    {
        get => _fractalParams.IfsC.X;
        set
        {
            if (Math.Abs(value - _fractalParams.IfsC.X) < ParameterConstants.FloatTolerance)
                return;
            var ifsC = _fractalParams.IfsC;
            ifsC.X = value;
            _fractalParams.IfsC = ifsC;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float IfsCy
    {
        get => _fractalParams.IfsC.Y;
        set
        {
            if (Math.Abs(value - _fractalParams.IfsC.Y) < ParameterConstants.FloatTolerance)
                return;
            var ifsC = _fractalParams.IfsC;
            ifsC.Y = value;
            _fractalParams.IfsC = ifsC;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public float IfsCz
    {
        get => _fractalParams.IfsC.Z;
        set
        {
            if (Math.Abs(value - _fractalParams.IfsC.Z) < ParameterConstants.FloatTolerance)
                return;
            var ifsC = _fractalParams.IfsC;
            ifsC.Z = value;
            _fractalParams.IfsC = ifsC;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public ObservableCollection<BranchVm> LSystemBranches
    {
        get => _lSystemBranches;
        set
        {
            _lSystemBranches = value;
            OnPropertyChanged();
            UpdateBranchesInFractalParams();
        }
    }

    public ObservableCollection<BranchColoringMode> AllowedLSystemBranchColoringModes { get; } =
    [
        BranchColoringMode.Flat, BranchColoringMode.Depth, BranchColoringMode.Y, BranchColoringMode.XY, BranchColoringMode.XYZ
    ];

    public BranchColoringMode SelectedLSystemBranchColoringMode
    {
        get => _fractalParams.LSystemBranchColoringMode;
        set
        {
            if (value == _fractalParams.LSystemBranchColoringMode)
                return;
            _fractalParams.LSystemBranchColoringMode = value;
            OnPropertyChanged();
            _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
        }
    }

    public ICommand AddBranchCommand { get; private set; }

    public ICommand DeleteRowCommand { get; private set; }

    public Visibility QuatEquationVisibility
    {
        get => _quatEquationVisibility;
        set
        {
            _quatEquationVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility ConstantC_Visibility
    {
        get => _constC_Visibility;
        set
        {
            _constC_Visibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility ShaderSceneTypeVisibility
    {
        get => _shaderSceneTypeVisibility;
        set
        {
            _shaderSceneTypeVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility RayTraceFieldVisibility
    {
        get => _rayTraceFieldVisibility;
        set
        {
            _rayTraceFieldVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility EscapeThresholdVisibility
    {
        get => _escapeThresholdVisibility;
        set
        {
            _escapeThresholdVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility NonCraneShaderVisibility
    {
        get => _lightingOnZeroIndexVisibility;
        set
        {
            _lightingOnZeroIndexVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility IfsVisibility
    {
        get => _ifsVisibility;
        set
        {
            _ifsVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility BailoutVisibility
    {
        get => _bailoutVisibility;
        set
        {
            _bailoutVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility IterationVisibility
    {
        get => _iterationVisibility;
        set
        {
            _iterationVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility IfsCenterVisibility
    {
        get => _ifsCenterVisibility;
        set
        {
            _ifsCenterVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility BackgroundVisibility
    {
        get => _backgroundVisibility;
        set
        {
            _backgroundVisibility = value;
            OnPropertyChanged();
        }
    }

    public Visibility LSystemVisibility
    {
        get => _lSystemVisibility;
        set
        {
            _lSystemVisibility = value;
            OnPropertyChanged();
        }
    }

#endregion // properties

#region handlers

    public void ExecuteIsVisibleChangedCommand(DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue != null && (bool)e.NewValue)
        {
            _suppressAutoCalculation = true;
            ImageWidth = _fractalParams.ImageSize.Width;
            ImageHeight = _fractalParams.ImageSize.Height;
            DisplayWidth = _fractalParams.ImageSize.Width;
            DisplayHeight = _fractalParams.ImageSize.Height;
            FromX = _fractalParams.FromX;
            ToX = _fractalParams.ToX;
            FromY = _fractalParams.FromY;
            ToY = _fractalParams.ToY;
            FromZ = _fractalParams.FromZ;
            ToZ = _fractalParams.ToZ;
            Bailout = _fractalParams.Bailout;
            Iterations = _fractalParams.Iterations;
            MaxRaySteps = _fractalParams.MaxRaySteps;
            MinRayDistance = _fractalParams.MinRayDistance;
            Distance = _fractalParams.Distance;
            MaxDistance = _fractalParams.MaxDistance;
            StepDivisor = _fractalParams.StepDivisor;

            SelectedQuatEquationType = _fractalParams.QuatEquation;
            SelectedSceneType = _fractalParams.SceneType;
            Transform1 = new TransformVm2(_fractalParams, _fractalParams.IfsTransform1, _onParamsChanged);
            Transform2 = new TransformVm2(_fractalParams, _fractalParams.IfsTransform2, _onParamsChanged);
            SelectedIfsEquationType = _fractalParams.IfsEquation;
            SelectedLSystemBranchColoringMode = _fractalParams.LSystemBranchColoringMode;
            _suppressAutoCalculation = false;
        }
    }

    private void NormalizeIfsC()
    {
        const float rad3 = 1.73205080757f;
        var ifsC = _fractalParams.IfsC;
        var norm = rad3 * Vector3.Normalize(ifsC);
        if (float.IsNaN(norm.X) || float.IsNaN(norm.Y) || float.IsNaN(norm.Z))
            norm = ParameterConstants.DefaultIfsC;
        _fractalParams.IfsC = norm;
        OnPropertyChanged(nameof(IfsCx));
        OnPropertyChanged(nameof(IfsCy));
        OnPropertyChanged(nameof(IfsCz));
        _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
    }

    private void AddBranch()
    {
        var newBranch = new BranchVm(new LSystemBranch());
        LSystemBranches.Add(newBranch);
    }

    private void DeleteRow(BranchVm itemToRemove)
    {
        if (itemToRemove != null && LSystemBranches.Contains(itemToRemove))
        {
            LSystemBranches.Remove(itemToRemove);
        }
    }

    private void DefaultFields()
    {
        _fractalParams = FractalParams.MakeDefaultParams(_fractalParams);
        RebuildParamsDependentViewModels();
        OnPropertyChanged(String.Empty);
        _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
    }

#endregion // handlers

    #region methods

    private void UpdateQuatEquationAndShaderSceneTypeVisibility()
    {
        QuatEquationVisibility = SelectedShaderType == ShaderType.FractalShader || SelectedShaderType == ShaderType.CraneShader || SelectedShaderType == ShaderType.CranePixel || 
            SelectedShaderType == ShaderType.CraneRaymarch || SelectedShaderType == ShaderType.ShadertoyShader ?
            Visibility.Visible : Visibility.Collapsed;

        // need to update later
        ShaderSceneTypeVisibility = SelectedShaderType == ShaderType.ShapeShader ? Visibility.Visible : Visibility.Collapsed;

        RayTraceFieldVisibility = SelectedShaderType == ShaderType.CraneRaymarch || SelectedShaderType == ShaderType.FractalShader || 
            _fractalParams.ShaderType == ShaderType.IFSShader ? Visibility.Visible : Visibility.Collapsed;

        EscapeThresholdVisibility = SelectedShaderType == ShaderType.CraneShader || SelectedShaderType == ShaderType.CranePixel ||
            SelectedShaderType == ShaderType.CraneRaymarch || SelectedShaderType == ShaderType.ShadertoyShader ?
            Visibility.Visible : Visibility.Collapsed;

        NonCraneShaderVisibility = SelectedShaderType == ShaderType.CraneShader || SelectedShaderType == ShaderType.ShadertoyShader 
            || SelectedShaderType == ShaderType.IFSShader ? Visibility.Collapsed : Visibility.Visible;

        IsCraneShader = _fractalParams.ShaderType == ShaderType.CraneShader || _fractalParams.ShaderType == ShaderType.ShadertoyShader;

        ConstantC_Visibility = SelectedShaderType == ShaderType.ShapeShader || SelectedShaderType == ShaderType.IFSShader || SelectedShaderType == ShaderType.LSystemShader ?
            Visibility.Collapsed : Visibility.Visible;

        IfsVisibility = SelectedShaderType == ShaderType.IFSShader ? Visibility.Visible : Visibility.Collapsed;

        BailoutVisibility = SelectedShaderType == ShaderType.ShapeShader || SelectedShaderType == ShaderType.LSystemShader || (SelectedShaderType == ShaderType.IFSShader && 
            (_fractalParams.IfsEquation == IfsEquationType.StandardNoBailout || _fractalParams.IfsEquation == IfsEquationType.KnightyNoBailout)) ?
            Visibility.Collapsed : Visibility.Visible;

        IterationVisibility = SelectedShaderType == ShaderType.ShapeShader ? Visibility.Collapsed : Visibility.Visible;

        IfsCenterVisibility = SelectedShaderType == ShaderType.IFSShader &&
            _fractalParams.IfsEquation != IfsEquationType.Test ? Visibility.Visible : Visibility.Collapsed;

        BackgroundVisibility = _fractalParams.ShaderType == ShaderType.CraneShader || _fractalParams.ShaderType == ShaderType.ShadertoyShader ||
            _fractalParams.ShaderType == ShaderType.IFSShader ? Visibility.Visible : Visibility.Collapsed;

        LSystemVisibility = SelectedShaderType == ShaderType.LSystemShader ? Visibility.Visible : Visibility.Collapsed;

        UpdateAllowedQuatEquations();
    }

    private void UpdateAllowedQuatEquations()
    {
        if (SelectedShaderType == ShaderType.FractalShader)
        {
            AllowedQuatEquations = new ObservableCollection<QuaternionEquationType>
            {
                QuaternionEquationType.Q_Squared, QuaternionEquationType.Q_Cubed, QuaternionEquationType.Q_InglesCubed
            };

            if (SelectedQuatEquationType == QuaternionEquationType.Q_CubedZZ2 || SelectedQuatEquationType == QuaternionEquationType.Q_CubedZ2Z)
                SelectedQuatEquationType = QuaternionEquationType.Q_Squared;
        }
        else
        {
            AllowedQuatEquations = new ObservableCollection<QuaternionEquationType>
            {
                QuaternionEquationType.Q_Squared, QuaternionEquationType.Q_Cubed, QuaternionEquationType.Q_CubedZZ2, QuaternionEquationType.Q_CubedZ2Z
            };

            if (SelectedQuatEquationType == QuaternionEquationType.Q_InglesCubed)
                SelectedQuatEquationType = QuaternionEquationType.Q_Squared;
        }
    }

    private void UpdateDefaultParametersWhenShaderTypeChanges(ShaderType oldType, ShaderType newType)
    {
        var paramsReplaced = false;
        if (oldType != ShaderType.LSystemShader && newType == ShaderType.LSystemShader)
        {
            _fractalParams = FractalParams.GetDefaultLsystemParams(_fractalParams.Palette.NumberOfColors);
            paramsReplaced = true;
        }
        else if (oldType == ShaderType.LSystemShader && newType != ShaderType.LSystemShader)
        {
            _fractalParams = FractalParams.GetDefaultNonLsystemParams(_fractalParams.Palette.NumberOfColors);
            paramsReplaced = true;
        }

        // This will all ready be set if the above conditions are met, but we set it here to ensure the shader type is updated in the fractal parameters.
        _fractalParams.ShaderType = newType;

        if (paramsReplaced)
            RebuildParamsDependentViewModels();
    }

    // Transform1/Transform2 and the branch wrappers hold references into _fractalParams, so they must be
    // rebuilt whenever _fractalParams is replaced with a new object.
    private void RebuildParamsDependentViewModels()
    {
        Transform1 = new TransformVm2(_fractalParams, _fractalParams.IfsTransform1, _onParamsChanged);
        Transform2 = new TransformVm2(_fractalParams, _fractalParams.IfsTransform2, _onParamsChanged);

        var suppressAutoCalculation = _suppressAutoCalculation;
        _suppressAutoCalculation = true;
        try
        {
            WrapBranches();
        }
        finally
        {
            _suppressAutoCalculation = suppressAutoCalculation;
        }
    }

    private void UpdateBranchesInFractalParams()
    {
        var branches = BranchUtil.UnwrapBranches(LSystemBranches);
        _fractalParams.LSystemBranches = branches;
        _onParamsChanged(_fractalParams, !_suppressAutoCalculation);
    }

    private void OnUsersCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        // Subscribe to new items
        if (e.NewItems != null)
        {
            foreach (INotifyPropertyChanged item in e.NewItems)
            {
                item.PropertyChanged += OnItemPropertyChanged;
            }
            UpdateBranchesInFractalParams();
        }

        // Unsubscribe from removed items to prevent memory leaks
        if (e.OldItems != null)
        {
            foreach (INotifyPropertyChanged item in e.OldItems)
            {
                item.PropertyChanged -= OnItemPropertyChanged;
            }
            UpdateBranchesInFractalParams();
        }
    }


    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(BranchVm.RelativePositionX) ||
            e.PropertyName == nameof(BranchVm.Attenuation) ||
            e.PropertyName == nameof(BranchVm.AngleXDegrees) ||
            e.PropertyName == nameof(BranchVm.AngleYDegrees) ||
            e.PropertyName == nameof(BranchVm.AngleZDegrees))
        {
            UpdateBranchesInFractalParams();
        }
    }

    private void WrapBranches()
    {
        var branches = BranchUtil.WrapBranches(_fractalParams.LSystemBranches);
        foreach (var branch in branches)
        {
            branch.PropertyChanged += OnItemPropertyChanged;
        }
        branches.CollectionChanged += OnUsersCollectionChanged;
        LSystemBranches = branches;
    }
    #endregion // methods
}

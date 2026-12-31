using Mjonir;
using Mjonir.Controls;
using Mjonir.Markup.Xaml;

namespace GpuInterop;

public class GpuDemo : UserControl
{
    public GpuDemo()
    {
        MjonirXamlLoader.Load(this);
    }
    
    private float _yaw = 5;

    public static readonly DirectProperty<GpuDemo, float> YawProperty =
        MjonirProperty.RegisterDirect<GpuDemo, float>("Yaw", o => o.Yaw, (o, v) => o.Yaw = v);

    public float Yaw
    {
        get => _yaw;
        set => SetAndRaise(YawProperty, ref _yaw, value);
    }

    private float _pitch = 5;

    public static readonly DirectProperty<GpuDemo, float> PitchProperty =
        MjonirProperty.RegisterDirect<GpuDemo, float>("Pitch", o => o.Pitch, (o, v) => o.Pitch = v);

    public float Pitch
    {
        get => _pitch;
        set => SetAndRaise(PitchProperty, ref _pitch, value);
    }


    private float _roll = 5;

    public static readonly DirectProperty<GpuDemo, float> RollProperty =
        MjonirProperty.RegisterDirect<GpuDemo, float>("Roll", o => o.Roll, (o, v) => o.Roll = v);

    public float Roll
    {
        get => _roll;
        set => SetAndRaise(RollProperty, ref _roll, value);
    }


    private float _disco;

    public static readonly DirectProperty<GpuDemo, float> DiscoProperty =
        MjonirProperty.RegisterDirect<GpuDemo, float>("Disco", o => o.Disco, (o, v) => o.Disco = v);

    public float Disco
    {
        get => _disco;
        set => SetAndRaise(DiscoProperty, ref _disco, value);
    }

    private string _info = string.Empty;

    public static readonly DirectProperty<GpuDemo, string> InfoProperty =
        MjonirProperty.RegisterDirect<GpuDemo, string>("Info", o => o.Info, (o, v) => o.Info = v);

    public string Info
    {
        get => _info;
        set => SetAndRaise(InfoProperty, ref _info, value);
    }
    
    private bool _discoVisible;

    public static readonly DirectProperty<GpuDemo, bool> DiscoVisibleProperty =
        MjonirProperty.RegisterDirect<GpuDemo, bool>("DiscoVisible", o => o.DiscoVisible,
            (o, v) => o._discoVisible = v);

    public bool DiscoVisible
    {
        get => _discoVisible;
        set => SetAndRaise(DiscoVisibleProperty, ref _discoVisible, value);
    }
    
    private IGpuDemo? _demo;

    public static readonly DirectProperty<GpuDemo, IGpuDemo?> DemoProperty =
        MjonirProperty.RegisterDirect<GpuDemo, IGpuDemo?>("Demo", o => o.Demo,
            (o, v) => o._demo = v);

    public IGpuDemo? Demo
    {
        get => _demo;
        set => SetAndRaise(DemoProperty, ref _demo, value);
    }

    protected override void OnPropertyChanged(MjonirPropertyChangedEventArgs change)
    {
        if (change.Property == YawProperty
            || change.Property == PitchProperty
            || change.Property == RollProperty
            || change.Property == DiscoProperty
            || change.Property == DemoProperty
           )
        {
            if (change.Property == DemoProperty)
                ((IGpuDemo?)change.OldValue)?.Update(null, 0, 0, 0, 0);
            _demo?.Update(this, Yaw, Pitch, Roll, Disco);
        }

        base.OnPropertyChanged(change);
    }
}

public interface IGpuDemo
{
    void Update(GpuDemo? parent, float yaw, float pitch, float roll, float disco);
}

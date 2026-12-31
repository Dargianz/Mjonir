using System;
using System.Diagnostics;
using Mjonir.Native.Interop;
using Mjonir.Rendering;

namespace Mjonir.Native;

internal sealed class MjonirNativeRenderTimer : NativeCallbackBase, IRenderTimer, IAvnActionCallback
{
    private readonly IAvnPlatformRenderTimer _platformRenderTimer;
    private readonly Stopwatch _stopwatch;
    private volatile Action<TimeSpan>? _tick;
    private bool _registered;

    public MjonirNativeRenderTimer(IAvnPlatformRenderTimer platformRenderTimer)
    {
        _platformRenderTimer = platformRenderTimer;
        _stopwatch = Stopwatch.StartNew();
    }

    public Action<TimeSpan>? Tick
    {
        get => _tick;
        set
        {
            if (value != null)
            {
                _tick = value;
                EnsureRegistered();
                _platformRenderTimer.Start();
            }
            else
            {
                _platformRenderTimer.Stop();
                _tick = null;
            }
        }
    }

    public bool RunsInBackground => _platformRenderTimer.RunsInBackground().FromComBool();

    private void EnsureRegistered()
    {
        if (!_registered)
        {
            _registered = true;
            var registrationResult = _platformRenderTimer.RegisterTick(this);
            if (registrationResult != 0)
            {
                throw new InvalidOperationException(
                    $"Mjonir.Native was not able to start the RenderTimer. Native error code is: {registrationResult}");
            }
        }
    }

    public void Run()
    {
        _tick?.Invoke(_stopwatch.Elapsed);
    }
}

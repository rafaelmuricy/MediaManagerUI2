using NAudio.CoreAudioApi;
using System;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

class Media
{
    public static string ChangeSelectedAudioDevice()
    {
        var deviceEnumerator = new MMDeviceEnumerator();
        var devices = deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).ToList();
        var device = deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);

        var activeDevice = devices.FirstOrDefault(d => d.ID == device.ID);

        var index = devices.IndexOf(activeDevice);

        string deviceId = string.Empty;
        string deviceName = string.Empty;

        if (devices.Count == index + 1)
        {
            deviceId = devices[0].ID;
            deviceName = devices[0].FriendlyName;
        }
        else
        {
            deviceId = devices[index + 1].ID;
            deviceName = devices[index + 1].FriendlyName;
        }

        SetDefaultAudioDevice(deviceId);

        return deviceName;


    }

    static void SetDefaultAudioDevice(string deviceId)
    {
        var policyConfig = new PolicyConfigClient() as IPolicyConfig;
        policyConfig?.SetDefaultEndpoint(deviceId, ERole.eMultimedia);
        policyConfig?.SetDefaultEndpoint(deviceId, ERole.eConsole);
        policyConfig?.SetDefaultEndpoint(deviceId, ERole.eCommunications);
    }

    [ComImport]
    [Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]
    class PolicyConfigClient
    {
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("f8679f50-850a-41cf-9c72-430f290290c8")]
    interface IPolicyConfig
    {
        int GetMixFormat();
        int GetDeviceFormat();
        int ResetDeviceFormat();
        int SetDeviceFormat();
        int GetProcessingPeriod();
        int SetProcessingPeriod();
        int GetShareMode();
        int SetShareMode();
        int GetPropertyValue();
        int SetPropertyValue();
        int SetDefaultEndpoint(string deviceId, ERole role);
        int SetEndpointVisibility();
    }

    enum ERole
    {
        eConsole,
        eMultimedia,
        eCommunications
    }
}

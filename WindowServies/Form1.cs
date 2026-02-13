using System.ServiceProcess;
namespace WindowServies
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices()
        {
            dgServicesList.Rows.Clear();
            dgServicesList.Columns.Clear();

            dgServicesList.Columns.Add("ServiceName", "Service Name");
            dgServicesList.Columns.Add("DisplayName", "Display Name");
            dgServicesList.Columns.Add("Status", "Status");

            ServiceController[] services = ServiceController.GetServices();

            foreach (ServiceController service in services)
            {
                dgServicesList.Rows.Add(
                    service.ServiceName,
                    service.DisplayName,
                    service.Status.ToString()
                    );
            }
        }

        private ServiceController GetSelectedService()
        {
            if (dgServicesList.Rows.Count == 0) return null;

            string serviceName = dgServicesList.SelectedRows[0].Cells[0].Value.ToString();
            return new ServiceController(serviceName);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var service = GetSelectedService();
            if (service == null) return;

            if (service.Status == ServiceControllerStatus.Stopped)
            {
                service.Start();
                service.WaitForStatus(ServiceControllerStatus.Running);
            }

            LoadServices();
        }

        private async void btnStop_Click(object sender, EventArgs e)
        {
            var service = GetSelectedService();
            if (service == null) return;

            try
            {
                if (service.Status == ServiceControllerStatus.Running)
                {
                    await Task.Run(() =>
                    {
                        service.Stop();
                        service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(20));
                    });
                }
            }
            catch (System.ComponentModel.Win32Exception ex) when (ex.Message.Contains("Access is denied"))
            {
                MessageBox.Show("Permission denied. Run the app as Administrator.");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"Service control failed: {ex.Message}");
            }
            finally
            {
                LoadServices();
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            var service = GetSelectedService();
            if (service == null) return;

            if (service.Status == ServiceControllerStatus.Running)
            {
                service.Stop();
                service.WaitForStatus(ServiceControllerStatus.Stopped);
            }

            service.Start();
            service.WaitForStatus(ServiceControllerStatus.Running);

            LoadServices();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadServices();
        }
    }
}

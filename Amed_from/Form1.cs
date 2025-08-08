using Grpc.Core;
using Grpc.Net.Client;
using GrpcServerSample; // 
namespace Amed_from
{
    public partial class Form1 : Form
    {
        private int _sabitNumara;      // TextBox'tan alýnacak sabit numara
        private int _artanNumara;      // Her mesajda artacak numara

        private bool _isStreamNotificationsRunning = false;
        private bool _isStreamContentNotificationsRunning = false;
        private CancellationTokenSource _ctsStreamNotifications;
        private CancellationTokenSource _ctsStreamContentNotifications;

        private CancellationTokenSource _cts;
        private NotificationProto.NotificationProtoClient _client;
        private GrpcChannel _channel;
        public Form1()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var httpHandler = new HttpClientHandler();
            httpHandler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            var channel = GrpcChannel.ForAddress("http://localhost:5001", new GrpcChannelOptions { HttpHandler = httpHandler });
            _client = new NotificationProto.NotificationProtoClient(channel);
        }





        private async void btnStream1_Click(object sender, EventArgs e)
        {
            _cts = new CancellationTokenSource();
            if (_isStreamNotificationsRunning)
            {
                MessageBox.Show("StreamNotifications zaten çalýþýyor.");
                return;
            }

            _isStreamNotificationsRunning = true;
            _ctsStreamNotifications = new CancellationTokenSource();

            try
            {
                var call = _client.StreamNotifications(new EmptyRequest());

                await foreach (var response in call.ResponseStream.ReadAllAsync(_ctsStreamNotifications.Token))
                {
                    if (listBox1.InvokeRequired)
                    {
                        listBox1.Invoke(() => listBox1.Items.Add(response.Message));
                    }
                    else
                    {
                        listBox1.Items.Add(response.Message);
                    }

                    if (listBox1.Items.Count > 10)
                    {
                        if (listBox1.InvokeRequired)
                        {
                            listBox1.Invoke(() => listBox1.Items.RemoveAt(0));
                        }
                        else
                        {
                            listBox1.Items.RemoveAt(0);
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}");
            }
            //finally
            //{
            //    _isStreamNotificationsRunning = false;
            //}
        }

        private async void btnStream2_Click(object sender, EventArgs e)
        {


            // TextBox kontrolü (0-9 arasý sayý)
            if (!int.TryParse(textBox1.Text, out _sabitNumara) || _sabitNumara < 0 || _sabitNumara > 9)
            {
                MessageBox.Show("Lütfen 0 ile 9 arasýnda bir rakam giriniz.");
                return;
            }

            // Artan numarayý sýfýrla
            _artanNumara = 1;

            if (_isStreamContentNotificationsRunning)
            {
                MessageBox.Show("StreamContentNotifications zaten çalýþýyor.");
                return;
            }

            _isStreamContentNotificationsRunning = true;
            _ctsStreamContentNotifications = new CancellationTokenSource();

            try
            {
                var call = _client.StreamContentNotifications(new ContentRequest { Title = textBox1.Text });

                await foreach (var response in call.ResponseStream.ReadAllAsync(_ctsStreamContentNotifications.Token))
                {
                    // Sadece sabit ve artan sayýyý kullanýyoruz
                    string yeniMesaj = $"{_sabitNumara} : {_artanNumara}";
                    _artanNumara++;

                    if (listBox1.InvokeRequired)
                    {
                        listBox1.Invoke(() =>
                        {
                            // Eðer listede max 10 satýr varsa en eskiyi sil
                            if (listBox1.Items.Count >= 10)
                            {
                                listBox1.Items.RemoveAt(0);
                            }

                            listBox1.Items.Add(yeniMesaj);
                        });
                    }
                    else
                    {
                        if (listBox1.Items.Count >= 10)
                        {
                            listBox1.Items.RemoveAt(0);
                        }
                        listBox1.Items.Add(yeniMesaj);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                listBox1.Invoke(() => listBox1.Items.Add("StreamContentNotifications durduruldu."));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}");
            }
            finally
            {
                _isStreamContentNotificationsRunning = false;
            }
        }

        private async void btnKes_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox2.Text, out int index))
            {
                if (index >= 0 && index < listBox1.Items.Count)
                {
                    string secilenMesaj = listBox1.Items[index].ToString();

                    // Mesajý göster
                    MessageBox.Show($"Index {index} mesajý:\n{secilenMesaj}", "Seçilen ve Silinen Mesaj");

                    // Mesajý sil
                    listBox1.Items.RemoveAt(index);
                }
                else
                {
                    MessageBox.Show("Geçerli bir index girin (0 ile 9 arasý).", "Uyarý");
                }
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir sayý girin.", "Uyarý");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void btnStop_Click_Click(object sender, EventArgs e)
        {
            //_ctsStreamNotifications?.Cancel();
            _ctsStreamContentNotifications?.Cancel();
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void silinen_index_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            _ctsStreamNotifications?.Cancel();
        }
        
    }
}

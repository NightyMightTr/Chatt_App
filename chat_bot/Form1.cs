using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace chat_bot
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string mesaj = textBox_Mesaj.Text.Trim();

            // 2. Boşsa işlem yapma
            if (string.IsNullOrWhiteSpace(mesaj)) return;

            // 3. Ekrana senin yazdığını hemen ekle (Test için)
            listBox_Sohbet.Items.Add("Sen: " + mesaj);
            textBox_Mesaj.Clear();

            try
            {
                // 4. Bot cevabını bekle
                string cevap = await BotCevapAl(mesaj);
                listBox_Sohbet.Items.Add("Bot: " + cevap);
            }
            catch (Exception ex)
            {
                // 5. Hata varsa yazdır
                listBox_Sohbet.Items.Add("Hata: " + ex.Message);
            }
        }

        private async Task<string> BotCevapAl(string soru)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {

                    string url = $"http://api.brainshop.ai/get?bid=15&key=0000000000000000&uid=user123&msg={Uri.EscapeDataString(soru)}";

                    var response = await client.GetStringAsync(url);

                    if (!string.IsNullOrEmpty(response))
                    {
                        // Gelen veriyi JSON olarak parçala
                        JObject json = JObject.Parse(response);

                        // BrainShop 'cnt' anahtarını kullanır
                        return json["cnt"]?.ToString() ?? "I didn't understand that.";
                    }
                }
                catch (Exception ex)
                {
                    // Bağlantı hatası varsa detayını gösterir
                    return "Connection Error: " + ex.Message;
                }
                return "No response from server.";
            }
        }

        private void textBox_Mesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGonder_Click(this, new EventArgs());
                e.SuppressKeyPress = true;
            }
        }
    }
}
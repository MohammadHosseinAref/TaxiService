using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.IO;

namespace Taxi
{
    public partial class Frm_Send_Email : FrmDesign
    {
        public Frm_Send_Email(): base("Frm_Send_Email")
        {
            InitializeComponent();
        }

        private void Btn_sned_Click(object sender, EventArgs e)
        {
            string ReceiversAddress =Txtb_Email.Text;


            string SendersPassword = Txtb_Pass.Text;

            string subject = Txtb_Subject.Text;


            string body = TxtB_text.Text;


            try
            {
                SmtpClient smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,  // 25 , 478
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(Txtb_Email.Text, SendersPassword),
                    Timeout = 9000
                };
                MailMessage message = new MailMessage(Txtb_Email.Text, ReceiversAddress, subject, body);

                System.Net.Mail.Attachment attachment;
                OpenFileDialog op = new OpenFileDialog();
                string file = "";
                if (op.ShowDialog() == DialogResult.OK)
                {
                    file = op.FileName;
                }
                attachment = new System.Net.Mail.Attachment(file);
                message.Attachments.Add(attachment);

                smtp.Send(message);
                MessageBox.Show("mail Sent");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }
    }
}

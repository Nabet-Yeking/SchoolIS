using SchoolIS.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS.Forms
{
    internal sealed class SharedBehaviour
    {
        public Panel SetupAnnouncementPanel(Announcement announce)
        {
            Panel panel = new Panel();
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Width = 760;
            panel.Margin = new Padding(10, 10, 10, 10);

            Label dateLbl = new Label();
            dateLbl.Width = 700;
            dateLbl.Text = $"Date : {announce.PostDate}";
            dateLbl.Font = new Font("Segoe", 9);
            dateLbl.Location = new Point(17, 13);

            Label subLbl = new Label();
            subLbl.Width = 700;
            subLbl.Text = $"Subject : {announce.Subject}";
            subLbl.Font = new Font("Segoe", 9);
            subLbl.Location = new Point(17, 52);

            TextBox MsgTxtBx = new TextBox();
            MsgTxtBx.BorderStyle = BorderStyle.None;
            MsgTxtBx.Multiline = true;
            MsgTxtBx.Text = announce.Message;
            MsgTxtBx.Location = new Point(22, 95);
            MsgTxtBx.Font = new Font("Segoe UI", 9);
            MsgTxtBx.Width = 738;

            int len = announce.Message.Length / 92;
            MsgTxtBx.Height = len * 31 + 31;
            panel.Height = 95 + 10 + MsgTxtBx.Height;

            panel.Controls.Add(dateLbl);
            panel.Controls.Add(subLbl);
            panel.Controls.Add(MsgTxtBx);
            return panel;
        }
    }
}
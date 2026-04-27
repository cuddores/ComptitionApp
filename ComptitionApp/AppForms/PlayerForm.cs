using ComptitionApp.CustomUserControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComptitionApp.AppForms;
using ComptitionApp.Models;

namespace ComptitionApp.AppForms
{
    public partial class PlayerForm : Form
    {
        public PlayerForm()
        {
            InitializeComponent();
        }

        private void PlayerForm_Load(object sender, EventArgs e)
        {
            ResultFlowLayout.Controls.Clear();

            var winners = Program.context.UserEventWinResult
                .OrderBy(w => w.Place)
                .ToList();

            foreach (var win in winners)
            {
                var control = new WinnerUserControl(win);
                ResultFlowLayout.Controls.Add(control);
            }
        }

        private void ReturnPlayerForm_Click(object sender, EventArgs e)
        {

        }
    }
}

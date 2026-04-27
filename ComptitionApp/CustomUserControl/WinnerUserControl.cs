using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComptitionApp.Models;
using ComptitionApp.AppForms;

namespace ComptitionApp.CustomUserControl
{
    public partial class WinnerUserControl : UserControl
    {
        private UserEventWinResult _userEventWinResult;
        public WinnerUserControl(UserEventWinResult userEventWinResult)
        {
            InitializeComponent();
            _userEventWinResult = userEventWinResult;
            SetWinner();
        }
        private void SetWinner()
        {
            PlaceNumber_Label.Text = $"{_userEventWinResult.Place}";
            Event_Label.Text = $"Мероприятие: {_userEventWinResult.Event.Name}";
            PlayerName_Label.Text = $"Участник: {_userEventWinResult.User.FullName}";
        }
    }
}

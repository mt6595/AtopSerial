using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace AtopSerial.Tools
{
    class InputDialog
    {
        public static Tuple<bool, string> OpenDialog(string prompt, string defaultInput = "", string title = null)
        {
            InputDialogWindow dialog = new InputDialogWindow(prompt, defaultInput, title);
            bool ret = dialog.ShowDialog() ?? false;
            return Tuple.Create(ret, dialog.Value);
        }

        /// <summary>
        /// 主题化消息弹窗（复用输入框窗口的样式与主题，随主题切换）
        /// </summary>
        /// <param name="content">弹窗内容</param>
        /// <param name="title">标题（可选，默认语言资源"提示"）</param>
        /// <param name="confirm">false=通知框（仅确定，恒返回 true）；true=确认框（确定/取消）</param>
        /// <returns>确认框返回用户是否点了确定；通知框恒为 true</returns>
        public static bool OpenMessage(string content, string title = null, bool confirm = false)
        {
            InputDialogWindow dialog = new InputDialogWindow(content, null, title,
                confirm ? InputDialogWindow.DialogButtons.OkCancel : InputDialogWindow.DialogButtons.Ok);
            bool ret = dialog.ShowDialog() ?? false;
            return confirm ? ret : true;
        }
    }

    class MessageBox
    {
        public static void Show(string s)
        {
            System.Windows.Forms.MessageBox.Show(
                s,
                "Notice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.ServiceNotification);
        }
        public static DialogResult ShowConfirm(string s)
        {
            return System.Windows.Forms.MessageBox.Show(
                s,
                "Notice",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.ServiceNotification);
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASM4._2
{
    public partial class Form1 : Form
    {
        private string currentFile = "";

        private bool isDirty = false;
        private bool isLoading = false;
        private bool isFormatting = false;

        public Form1()
        {
            InitializeComponent();

            // MENU EVENTS

            mnuNew.Click += delegate { NewFile(); };
            mnuOpen.Click += delegate { OpenFile(); };
            mnuSave.Click += delegate { SaveFile(); };
            mnuExit.Click += delegate { Close(); };

            mnuCompile.Click += delegate { CompileCode(); };
            mnuExecute.Click += delegate { RunCode(); };

            // TOOLBAR EVENTS

            tsbNew.Click += delegate { NewFile(); };
            tsbOpen.Click += delegate { OpenFile(); };
            tsbSave.Click += delegate { SaveFile(); };
            tsbCompile.Click += delegate { CompileCode(); };
            tsbRun.Click += delegate { RunCode(); };

            // EDITOR EVENTS

            rtbCode.TextChanged += RtbCode_TextChanged;

            rtbCode.VScroll += delegate
            {
                pnlLineNumbers.Invalidate();
            };

            rtbCode.Resize += delegate
            {
                pnlLineNumbers.Invalidate();
            };

            rtbCode.SelectionChanged += delegate
            {
                pnlLineNumbers.Invalidate();
            };

            rtbCode.MouseWheel += delegate
            {
                pnlLineNumbers.Invalidate();
            };

            pnlLineNumbers.Paint +=
                PnlLineNumbers_Paint;

            FormClosing += Form1_FormClosing;
        }

        // =====================================
        // 1. NEW FILE
        // =====================================

        private void NewFile()
        {
            if (!ConfirmSave())
                return;

            isLoading = true;

            rtbCode.Clear();

            currentFile = "";
            isDirty = false;

            isLoading = false;

            Text = "Untitled.cpp - Editor C";

            SetStatus("Ready", Color.Black);

            pnlLineNumbers.Invalidate();
        }

        // =====================================
        // 2. OPEN FILE
        // =====================================

        private void OpenFile()
        {
            if (!ConfirmSave())
                return;

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Open C++ File";
                dlg.Filter = "C++ Files (*.cpp)|*.cpp";

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    isLoading = true;

                    currentFile = dlg.FileName;

                    rtbCode.Text =
                        File.ReadAllText(currentFile);

                    isLoading = false;
                    isDirty = false;

                    Text = Path.GetFileName(currentFile)
                        + " - Editor C";

                    HighlightSyntax();

                    SetStatus(
                        "File opened successfully",
                        Color.Green);

                    pnlLineNumbers.Invalidate();
                }
                catch (Exception ex)
                {
                    isLoading = false;

                    MessageBox.Show(
                        ex.Message,
                        "Open Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // =====================================
        // 3. SAVE FILE
        // =====================================

        private bool SaveFile()
        {
            if (string.IsNullOrEmpty(currentFile))
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Title = "Save C++ File";
                    dlg.Filter = "C++ Files (*.cpp)|*.cpp";
                    dlg.DefaultExt = "cpp";
                    dlg.AddExtension = true;
                    dlg.FileName = "Untitled.cpp";

                    if (dlg.ShowDialog() != DialogResult.OK)
                        return false;

                    currentFile = dlg.FileName;
                }
            }

            try
            {
                File.WriteAllText(
                    currentFile,
                    rtbCode.Text,
                    new UTF8Encoding(false));

                isDirty = false;

                Text = Path.GetFileName(currentFile)
                    + " - Editor C";

                SetStatus(
                    "File saved successfully",
                    Color.Green);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // =====================================
        // 4. CONFIRM SAVE
        // =====================================

        private bool ConfirmSave()
        {
            if (!isDirty)
                return true;

            DialogResult result = MessageBox.Show(
                "Bạn có muốn lưu thay đổi không?",
                "Save Confirmation",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                return SaveFile();

            if (result == DialogResult.No)
                return true;

            return false;
        }

        private void Form1_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (!ConfirmSave())
                e.Cancel = true;
        }

        // =====================================
        // 5. TEXT CHANGED
        // =====================================

        private void RtbCode_TextChanged(
            object sender,
            EventArgs e)
        {
            if (!isLoading && !isFormatting)
            {
                isDirty = true;

                string fileName;

                if (string.IsNullOrEmpty(currentFile))
                    fileName = "Untitled.cpp";
                else
                    fileName = Path.GetFileName(currentFile);

                Text = fileName + "* - Editor C";
            }

            pnlLineNumbers.Invalidate();

            HighlightSyntax();
        }

        // =====================================
        // 6. SYNTAX HIGHLIGHTING
        // =====================================

        private void HighlightSyntax()
        {
            if (isFormatting)
                return;

            isFormatting = true;

            int oldStart = rtbCode.SelectionStart;
            int oldLength = rtbCode.SelectionLength;

            try
            {
                string code = rtbCode.Text;

                rtbCode.SelectAll();
                rtbCode.SelectionColor = Color.Black;

                string pattern =
                    @"(?<comment>//[^\r\n]*|/\*[\s\S]*?\*/)" +
                    @"|(?<string>""(?:\\.|[^""\\])*"")" +
                    @"|(?<keyword>\b(?:int|float|double|char|void|" +
                    @"if|else|for|while|do|switch|case|break|" +
                    @"continue|return|class|struct|public|private|" +
                    @"const|static|long|short|unsigned|bool|true|" +
                    @"false|nullptr|using|namespace|include|define|" +
                    @"main|string|cout|cin|endl)\b)";

                MatchCollection matches =
                    Regex.Matches(code, pattern);

                foreach (Match match in matches)
                {
                    Color color = Color.Black;

                    if (match.Groups["comment"].Success)
                    {
                        color = Color.Green;
                    }
                    else if (match.Groups["string"].Success)
                    {
                        color = Color.Brown;
                    }
                    else if (match.Groups["keyword"].Success)
                    {
                        color = Color.Blue;
                    }

                    rtbCode.Select(
                        match.Index,
                        match.Length);

                    rtbCode.SelectionColor = color;
                }
            }
            finally
            {
                int safeStart = Math.Min(
                    oldStart,
                    rtbCode.TextLength);

                int safeLength = Math.Min(
                    oldLength,
                    rtbCode.TextLength - safeStart);

                rtbCode.Select(safeStart, safeLength);

                isFormatting = false;
            }
        }

        // =====================================
        // 7. LINE NUMBERS
        // =====================================

        private void PnlLineNumbers_Paint(
            object sender,
            PaintEventArgs e)
        {
            e.Graphics.Clear(pnlLineNumbers.BackColor);

            using (Font font = new Font(
                "Cascadia Mono", 10F))
            using (Brush brush = new SolidBrush(Color.Gray))
            {
                int totalLines = rtbCode.Lines.Length;

                for (int i = 0; i < totalLines; i++)
                {
                    int index =
                        rtbCode.GetFirstCharIndexFromLine(i);

                    if (index < 0)
                        continue;

                    Point position =
                        rtbCode.GetPositionFromCharIndex(index);

                    if (position.Y < -20 ||
                        position.Y > pnlLineNumbers.Height)
                        continue;

                    e.Graphics.DrawString(
                        (i + 1).ToString(),
                        font,
                        brush,
                        5,
                        position.Y + 2);
                }
            }
        }

        // =====================================
        // 8. CHECK FILE BEFORE COMPILING
        // =====================================

        private bool EnsureSaved()
        {
            if (string.IsNullOrEmpty(currentFile) || isDirty)
                return SaveFile();

            return true;
        }

        // =====================================
        // 9. COMPILE - F6
        // =====================================

        private bool CompileCode()
        {
            if (!EnsureSaved())
                return false;

            string directory =
                Path.GetDirectoryName(currentFile);

            string exeFile = Path.Combine(
                directory,
                Path.GetFileNameWithoutExtension(currentFile)
                + ".exe");

            try
            {
                ProcessStartInfo psi =
                    new ProcessStartInfo();

                psi.FileName = "gcc.exe";

                psi.WorkingDirectory = directory;

                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;

                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;

                psi.Arguments =
                    "-x c++ -std=c++17 \"" +
                    currentFile +
                    "\" -o \"" +
                    exeFile +
                    "\" -lstdc++";

                SetStatus(
                    "Compiling...",
                    Color.DarkOrange);

                using (Process process = Process.Start(psi))
                {
                    if (process == null)
                        throw new Exception("Cannot start GCC.");

                    string output =
                        process.StandardOutput.ReadToEnd();

                    string error =
                        process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        SetStatus(
                            "Compilation succeeded.",
                            Color.Green);

                        return true;
                    }

                    string errorMessage;

                    if (string.IsNullOrWhiteSpace(error))
                        errorMessage = output;
                    else
                        errorMessage = error;

                    SetStatus(
                        "Compilation error",
                        Color.Red);

                    MessageBox.Show(
                        errorMessage,
                        "Compilation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }
            }
            catch (Exception ex)
            {
                SetStatus(
                    "Compiler error",
                    Color.Red);

                MessageBox.Show(
                    "Không thể chạy gcc.exe.\n" +
                    "Hãy kiểm tra GCC và Windows PATH.\n\n" +
                    ex.Message,
                    "Compiler Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // =====================================
        // 10. EXECUTE - F5
        // =====================================

        private void RunCode()
        {
            if (!CompileCode())
                return;

            string exeFile = Path.Combine(
                Path.GetDirectoryName(currentFile),
                Path.GetFileNameWithoutExtension(currentFile)
                + ".exe");

            try
            {
                ProcessStartInfo psi =
                    new ProcessStartInfo();

                psi.FileName = exeFile;

                psi.WorkingDirectory =
                    Path.GetDirectoryName(exeFile);

                psi.UseShellExecute = true;

                Process.Start(psi);

                SetStatus(
                    "Program started.",
                    Color.Green);
            }
            catch (Exception ex)
            {
                SetStatus(
                    "Execution error",
                    Color.Red);

                MessageBox.Show(
                    ex.Message,
                    "Execution Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // 11. STATUS STRIP
        // =====================================

        private void SetStatus(
            string message,
            Color color)
        {
            tsslStatus.Text = message;
            tsslStatus.ForeColor = color;
            tsslStatus.ToolTipText = message;
        }

        private void tsbNew_Click(object sender, EventArgs e)
        {

        }
    }
}

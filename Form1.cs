using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TouchRemote
{
  public enum OptionActions { Nothing, Update, Exit }

  public partial class Form1 : Form
  {
    private const string REGROOT = @"Software\Jorg\TouchRemote";
    private static readonly string _exePath = Environment.GetCommandLineArgs()[0];
    private static readonly string _exeName = Path.GetFileName(_exePath);
    private static readonly string _confPath = Path.Combine
      (Path.GetDirectoryName(_exePath),
      Path.GetFileNameWithoutExtension(_exeName) + ".conf"
    );

    //string ButtonID = ButtonGroup + ButtonName
    private static Dictionary<string, TouchButton> _buttons;
    private static List<string> _groups;
    private static string _active;
    private static string _default; //used to reset size on exit

    private bool _adjustingForm = false;
    private int _lastButtonHeight = 0;
    private int _lastButtonCount = 0;

    private const int SpacerY = -1;

    private const int MINBUTTONWIDTH = 48;
    private const int MINBUTTONHEIGHT = 32;
    private const int DEFAULTBUTTONWIDTH = 64;
    private const int DEFAULTBUTTONHEIGHT = 48;

    const int WM_NCRBUTTONDOWN = 0xA4;
    const int WS_EX_NOACTIVATE = 0x08000000;

    private bool _optionsWindowOpen = false;
    private Timer _topMostTimer;

    public Form1()
    {
      InitializeComponent();
      _topMostTimer = new Timer();
      _topMostTimer.Interval = 1000; // check every second
      _topMostTimer.Tick += TopMostTimer_Tick;
      _topMostTimer.Start();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      focusLabel.SendToBack();

      _buttons = new Dictionary<string, TouchButton>();

      FileInfo fi = new FileInfo(_confPath);
      if (fi.Exists) LoadButtons(fi);
      else
      {
        LoadDefaults();
        DialogResult dr = MessageBox.Show("Would you like to create a default conf file?", "TouchRemot", MessageBoxButtons.YesNo);
        if (dr == DialogResult.Yes) SaveButtons(fi);
      }

      UpdateGroups();
      ResetButtons();
      LoadLocation();
    }

    public void ActivateGroup(string GroupName)
    {
      if (_groups.Contains(GroupName))
        _active = GroupName;
      else if (!_groups.Contains(_active))
        if (_groups.Count > 0) _active = _groups[0];
        else _active = "";

      if (_active == "") this.Text = "TRemote";
      else this.Text = _active;
    }

    private void UpdateGroups()
    {
      _groups = new List<string>();
      foreach (TouchButton tb in _buttons.Values)
        if (!_groups.Contains(tb.Group))
          _groups.Add(tb.Group);
    }

    protected void ResetButtons()
    {
      this.SuspendLayout();

      List<string> toRemove = new List<string>();

      foreach (Control o in this.Controls)
        if (o.GetType() == typeof(Button))
          toRemove.Add(o.Name);

      foreach (string s in toRemove)
      {
        Control c = this.Controls[s];
        this.Controls.Remove(c);
        c.Dispose();
      }

      foreach (TouchButton tb in _buttons.Values)
        if (tb.Group == _active)
          AddButtonToForm(tb);

      AdjustForm();

      this.ResumeLayout();
    }

    protected override void WndProc(ref Message m)
    {
      if (m.Msg == WM_NCRBUTTONDOWN)
        titleBar_rightButtonDown();
      else
        base.WndProc(ref m);
    }

    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams ret = base.CreateParams;
        ret.ExStyle |= WS_EX_NOACTIVATE;
        return ret;
      }
    }

    private void shared_GotFocus(object sender, EventArgs e)
    {
      focusLabel.Focus();
    }

    private void titleBar_rightButtonDown()
    {
      _optionsWindowOpen = true;
      this.TopMost = false;
      OptionsForm of = new OptionsForm(_groups, _active);
      of.Location = this.Location;
      of.Refresh();
      of.ShowDialog(this);
      OptionActions oa = of.Action;
      _optionsWindowOpen = false;
      this.TopMost = true;

      if (oa == OptionActions.Exit) this.Close();
      else if (oa == OptionActions.Update)
      {
        ActivateGroup(of.ActiveGroup);
        ResetButtons();
      }
    }

    private void managedButton_MouseUp(object sender, MouseEventArgs e)
    {
      if (sender.GetType() != typeof(Button)) return;
      Button b = (Button)sender;

      if (e.Button == MouseButtons.Left)
        DoButtonAction(b.Name);

      focusLabel.Focus();
    }

    private void DoButtonAction(string ButtonID)
    {
      TouchButton b = _buttons[ButtonID];
      SendKeys.Send(b.Keys);
    }

    private void AddButtonToForm(TouchButton TButton)
    {
      Button b = new Button();
      b.Padding = new Padding(0);
      b.Text = TButton.Name;
      b.Name = TButton.Group + TButton.Name;
      b.Location = new System.Drawing.Point(0, 0);
      b.Size = new System.Drawing.Size(MINBUTTONWIDTH, MINBUTTONHEIGHT);
      b.UseVisualStyleBackColor = false;
      b.MouseUp += new MouseEventHandler(managedButton_MouseUp);
      b.GotFocus += new EventHandler(shared_GotFocus);
      this.Controls.Add(b);
    }

    private void AdjustForm()
    {
      if (_adjustingForm) return;
      if (_buttons == null || _buttons.Count < 1) return;
      if (_groups == null || _groups.Count < 1) return;
      if (_active == null || _active == "") return;

      int bc = 0; //button count
      foreach (Control c in this.Controls)
        if (c.GetType() == typeof(Button)) bc++;

      if (bc < 1) return;

      _adjustingForm = true; //prevent us from reacting to our own resizing

      //since we want perfect fit, we start with a button size that fits the client size
      int bY = (this.ClientRectangle.Height / bc) - SpacerY; //first guess

      //if the number of buttons has changed but was not 0, try to reuse the button height
      if (_lastButtonCount != 0 && _lastButtonCount != bc)
        bY = _lastButtonHeight;

      //make sure that does not leave us will button that are too short
      if (bY < MINBUTTONHEIGHT) bY = MINBUTTONHEIGHT;

      //get client X size which is also the button width
      int csX = this.ClientRectangle.Width; //buttons simply match the current width

      //make sure it has not been made too narrow
      if (csX < MINBUTTONWIDTH) csX = MINBUTTONWIDTH;

      //calculate client Y size
      int csY = bc * (bY + SpacerY);

      //resize the form to exactly match buttons
      this.SetClientSizeCore(this.ClientSize.Width, csY);

      //save to try and reuse if the button count changes
      _lastButtonHeight = bY;
      _lastButtonCount = bc;

      //Now adjust the buttons to fit the form
      int i = 0;
      foreach (Control o in this.Controls)
        if (o.GetType() == typeof(Button))
        {
          int newY = i * (bY + SpacerY);
          o.Location = new Point(0, newY);
          o.Size = new Size(csX, bY);
          o.TabIndex = i;
          i++;
        }

      focusLabel.Left = this.Width + 10;
      focusLabel.Top = this.Height + 10;

      _adjustingForm = false;
    }

    private void Form1_Resize(object sender, EventArgs e)
    {
      AdjustForm();
    }

    public void SaveButtons(FileInfo OptionsFile)
    {
      try
      {
        using (var sw = new StreamWriter(OptionsFile.OpenWrite()))
        {
          sw.WriteLine(@"#SendKeys info: https://msdn.microsoft.com/en-US/library/system.windows.forms.sendkeys.send(v=vs.110).aspx");
          sw.WriteLine(@"#Example Special Keys: {UP} {DOWN} {LEFT} {Right} {DEL} {BS} {TAB}");
          sw.WriteLine("active=" + _active);
          foreach (TouchButton b in _buttons.Values)
            sw.WriteLine("button={0}|{1}|{2}", b.Group, b.Name, b.Keys);
        }
      }
      catch (SystemException se) { ShowError(se); }
    }

    public void LoadButtons(FileInfo OptionsFile)
    {
      if (!OptionsFile.Exists) return;

      //string newActive = "";

      StreamReader sr = null;
      try
      {
        sr = OptionsFile.OpenText();
        while (!sr.EndOfStream)
        {
          string line = sr.ReadLine();
          if (line.StartsWith("#")) continue;
          string[] parts = line.Split("=".ToCharArray(), 2);
          if (parts.Length < 2) continue;
          switch (parts[0])
          {
            case "button":
              TouchButton tb = new TouchButton(parts[1]);
              if (tb.Name != "") AddButton(tb);
              //first button found it made active if no other active is found
              if (_default == "") _default = tb.Name;
              break;
            case "active":
              _default = parts[1];
              //newActive = parts[1];
              break;
            default:
              break;
          }
        }
      }
      catch (SystemException se) { ShowError(se); }
      finally { if (sr != null) sr.Close(); }

      UpdateGroups();
      ActivateGroup(_default);
    }

    public void LoadDefaults()
    {
      AddButton(new TouchButton("CCP|Cut|^x"));
      AddButton(new TouchButton("CCP|Copy|^c"));
      AddButton(new TouchButton("CCP|Paste|^v"));
      AddButton(new TouchButton("CCP|Home|{Home}"));
      AddButton(new TouchButton("CCP|End|{End}"));
      AddButton(new TouchButton("CCP|SA|^a"));
      UpdateGroups();
      ActivateGroup("CCP");
    }

    private void AddButton(TouchButton TButton)
    {
      _buttons.Add(TButton.Group + TButton.Name, TButton);
    }

    private void ShowError(SystemException se)
    {
      string msg = se.Message;
      if (se.InnerException != null) msg += "\r\n" + se.InnerException.Message;
      MessageBox.Show(msg, "TouchRemoteOptions", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void SaveLocation()
    {
      using (var rk = Registry.CurrentUser.OpenSubKey(REGROOT, true) ??
                   Registry.CurrentUser.CreateSubKey(REGROOT, RegistryKeyPermissionCheck.ReadWriteSubTree))
      {
        if (rk == null) return;
        rk.SetValue("Left", this.Left, RegistryValueKind.DWord);
        rk.SetValue("Top", this.Top, RegistryValueKind.DWord);
        rk.SetValue("Width", this.Width, RegistryValueKind.DWord);
        rk.SetValue("Height", this.Height, RegistryValueKind.DWord);
      }
    }

    private void LoadLocation()
    {
      RegistryKey rk = Registry.CurrentUser.OpenSubKey(REGROOT, RegistryKeyPermissionCheck.ReadSubTree);
      if (rk == null) return;

      int newLeft = (int)rk.GetValue("Left", 0);
      int newTop = (int)rk.GetValue("Top", 0);
      int newWidth = (int)rk.GetValue("Width", 0);
      int newHeight = (int)rk.GetValue("Height", 0);

      if (newLeft != 0) this.Left = newLeft;
      if (newTop != 0) this.Top = newTop;
      if (newWidth != 0) this.Width = newWidth;
      if (newHeight != 0) this.Height = newHeight;

      this.Refresh();
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
      ActivateGroup(_default); //reactivate the default group so save locaton will be for the correct button size.
      AdjustForm();
      ResetButtons();
      SaveLocation();
    }

    private void TopMostTimer_Tick(object sender, EventArgs e)
    {
      if (!_optionsWindowOpen && !this.TopMost)
      {
        this.TopMost = true;
      }
    }

    public class TouchButton
    {
      public string Group;
      public string Name;
      public string Keys;

      public TouchButton()
      {
        this.Group = "";
        this.Name = "";
        this.Keys = "";
      }

      public TouchButton(string Group, string Name, string Keys)
      {
        this.Group = Group;
        this.Name = Name;
        this.Keys = Keys;
      }

      public TouchButton(string EncodedButton) : this()
      {
        string[] subparts = EncodedButton.Split("|".ToCharArray(), 3);
        if (subparts.Length < 3) return;
        Group = subparts[0].Trim();
        Name = subparts[1].Trim();
        Keys = subparts[2];
      }
    }


  }
}
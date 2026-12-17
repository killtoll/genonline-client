using System;
using System.Text;
using System.Drawing;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Runtime.InteropServices;

sealed class KT : Form {
    const string MapName="The World by KT - Harbor Compact";
    static Color C(string s) { return ColorTranslator.FromHtml("#"+s); }
    static readonly Color Back=C("1C1110"), Surface=C("321B18"), Cream=C("FFF0D8"), Muted=C("D0B7A4"), Gold=C("E7B165"), Line=C("674033");
    static readonly string Root=AppDomain.CurrentDomain.BaseDirectory, Game=Path.Combine(Root,"Client"), Exe=Path.Combine(Game,"KT120Game.exe");
    readonly List<Control> launch=new List<Control>();
    readonly List<Size> sizes=new List<Size>();
    int preset=2;
    readonly int[] targets={0,3840,5120,7680};
    readonly string[] grades={"Native","4K","5K","8K"};
    readonly Button[] pick=new Button[4];
    Label summary;
    CheckBox occlusion;
    ComboBox resolution; Label status; Image art, mark; Process active;
    readonly float scale;
    readonly Timer timer=new Timer(){Interval=1000};
    readonly bool preview;
    int verifiedActions;
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    int S(float i) {return (int)Math.Round(i*scale);}
    Rectangle R(float x,float y,float w,float h){return new Rectangle(S(x),S(y),S(w),S(h));}
    Font Face(float pt, bool bold=false){return new Font("Segoe UI",pt*scale, bold?FontStyle.Bold:FontStyle.Regular, GraphicsUnit.Pixel);}
    Label L(string text,int x,int y,int width,int height,float pt, Color fg, Color bg,bool bold=false){
        var l=new Label{Text=text,Font=Face(pt,bold),ForeColor=fg,BackColor=bg,AutoSize=false,TextAlign=ContentAlignment.MiddleLeft,Bounds=R(x,y,width,height),UseMnemonic=false};
        Controls.Add(l);return l;
    }
    Button B(string title,int x,int y,int w,int h,bool primary,Action action) {
        var b=new Button{Text=title,Font=Face(16,true),Cursor=Cursors.Hand,UseVisualStyleBackColor=false,BackColor=primary?Gold:Surface,
          ForeColor=primary?Back:Cream,FlatStyle=FlatStyle.Flat,Bounds=R(x,y,w,h),TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(S(13),0,0,0)};
        b.FlatAppearance.BorderSize=primary?0:1;b.FlatAppearance.BorderColor=C("85503A");b.FlatAppearance.MouseOverBackColor=primary?C("FFD494"):C("583027");
        b.Click+=(s,e)=>action();Controls.Add(b);return b;
    }
    KT(bool test){
        preview=test;Text="KT Lounge   /   Zero Hour Ultra HD    /    120 Hz    •    64-bit";AutoScaleMode=AutoScaleMode.None;
        using(var g=Graphics.FromHwnd(IntPtr.Zero)){
          var desk=Screen.PrimaryScreen.WorkingArea;
          scale=test?1f:Math.Min(Math.Max(1f,g.DpiX/96f),Math.Min((desk.Width-40)/1030f,(desk.Height-70)/594f));
        }
        StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;DoubleBuffered=true;
        ClientSize=new Size(S(1030),S(594));BackColor=Back;ForeColor=Cream;Font=Face(14);
        if(File.Exists(Exe))try{Icon=Icon.ExtractAssociatedIcon(Exe);}catch{}
        if(File.Exists(Path.Combine(Root,"Lounge.png"))) using(var img=Image.FromFile(Path.Combine(Root,"Lounge.png")))art=new Bitmap(img);
        if(File.Exists(Path.Combine(Root,"KT.png"))) using(var img=Image.FromFile(Path.Combine(Root,"KT.png")))mark=new Bitmap(img);
        var maps=B("Map folder",437,518,135,40,false,OpenMap);maps.Font=Face(14,true);
        var compare=B("Compare",308,518,118,40,false,()=>{var f=Path.Combine(Root,"Compare.html");if(File.Exists(f))Process.Start(new ProcessStartInfo(f){UseShellExecute=true});});
        compare.Font=Face(14,true);
        L("ZERO HOUR",634,44,234,36,26,Cream,Back,true);
        L("ULTRA HD    /    120 Hz    /    x64",635,83,234,22,13,Gold,Back,true);
        launch.Add(B("Game menu",634,129,364,52,true,()=>StartGame(0)));
        launch.Add(B("Defcon 6",634,192,177,50,false,()=>StartGame(3)));
        launch.Add(B("Harbor",821,192,177,50,false,()=>StartGame(2)));
        launch.Add(B("Private LAN",634,253,364,50,false,()=>StartGame(1)));
        L("3D SCENE",635,320,114,20,13,Gold,Back,true);
        occlusion=new CheckBox{Text="Contact shadows",Checked=true,ForeColor=Cream,BackColor=Back,FlatStyle=FlatStyle.Flat,Font=Face(14),Bounds=R(849,316,160,26)};
        Controls.Add(occlusion);
        for(int k=0;k<4;k++){
            int j=k;pick[k]=B(grades[k],635+k*93,349,84,38,false,()=>{preset=j;RefreshMode();});
            pick[k].TextAlign=ContentAlignment.MiddleCenter;pick[k].Padding=Padding.Empty;pick[k].Font=Face(15,true);
        }
        summary=L("",635,392,370,25,14,Muted,Back);
        L("DISPLAY",635,428,86,24,13,Gold,Back,true);
        resolution=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,Bounds=R(716,427,281,35),Font=Face(14),BackColor=Surface,ForeColor=Cream};
        var display=Screen.PrimaryScreen.Bounds.Size;
        resolution.Items.Add("Borderless  ·  "+display.Width+" × "+display.Height);
        sizes.Add(display);
        foreach(var r in new Size[]{new Size(1280,720),new Size(1600,900),new Size(1920,1080),new Size(2560,1440),new Size(3840,2160)}){
            var work=Screen.PrimaryScreen.WorkingArea;
            if(r.Width+16<=work.Width && r.Height+42<=work.Height){resolution.Items.Add("Window  ·  "+r.Width+" × "+r.Height);sizes.Add(r);}
        }
        resolution.SelectedIndex=0;
        resolution.SelectedIndexChanged+=(s,e)=>RefreshMode();
        RefreshMode();
        resolution.DrawMode=DrawMode.OwnerDrawFixed;resolution.ItemHeight=S(27);
        resolution.DrawItem+=(sender,e)=>{
            if(e.Index<0) return;
            bool hover=(e.State & DrawItemState.Selected)!=0 && (e.State & DrawItemState.ComboBoxEdit)==0;
            using(var fill=new SolidBrush(hover?C("63301E"):Surface))e.Graphics.FillRectangle(fill,e.Bounds);
            TextRenderer.DrawText(e.Graphics,resolution.Items[e.Index].ToString(),resolution.Font,new Rectangle(e.Bounds.X+S(8),e.Bounds.Y,e.Bounds.Width-S(9),e.Bounds.Height),Cream,TextFormatFlags.Left|TextFormatFlags.VerticalCenter);
        };
        Controls.Add(resolution);
        status=L("",635,478,362,42,14,Muted,Back,true);
        L("Solo and private LAN with matching Ultra HD clients.",635,519,364,30,14,Muted,Back);
        Check();timer.Tick+=(s,e)=>{if(active!=null && active.HasExited){var code=active.ExitCode;active.Dispose();active=null;Check();if(code!=0)SetStatus("Game closed with an error. See LocalSettings logs.",false);}};timer.Start();
        FormClosed+=(s,e)=>{timer.Dispose();if(art!=null)art.Dispose();if(mark!=null)mark.Dispose();};
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        Graphics g=e.Graphics;
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        if(art!=null)g.DrawImage(art,R(0,0,1056,594));
        using(var b=new LinearGradientBrush(R(0,0,1031,594),Color.FromArgb(23,48,8,2),Color.FromArgb(178,30,3,2),0f))g.FillRectangle(b,R(0,0,1030,594));
        using(var b=new LinearGradientBrush(R(0,359,600,237),Color.FromArgb(0,21,8,6),Color.FromArgb(246,16,7,5),90f))g.FillRectangle(b,R(0,360,600,234));
        using(var b=new LinearGradientBrush(R(0,0,600,155),Color.FromArgb(170,15,7,5),Color.FromArgb(0,15,7,5),90f))g.FillRectangle(b,R(0,0,600,155));
        using(var b=new SolidBrush(Back))g.FillRectangle(b,R(600,0,430,594));
        using(var b=new LinearGradientBrush(R(596,0,6,594),C("6A3E22"),Gold,90f))g.FillRectangle(b,R(597,0,3,594));
        using(var p=new Pen(Line)){g.DrawLine(p,S(635),S(312),S(998),S(312));g.DrawLine(p,S(635),S(470),S(998),S(470));}
        if(mark!=null){g.DrawImage(mark,R(887,48,109,52),0,0,mark.Width,mark.Height*94/100,GraphicsUnit.Pixel);using(var p=new Pen(C("BE8245")))g.DrawRectangle(p,R(887,48,109,52));}
        using(var line=new Pen(Gold,S(2)))g.DrawLine(line,S(36),S(436),S(80),S(436));
        DrawText(g,"K T    /    Z E R O   H O U R",33,448,13,Gold,true);
        DrawText(g,"Ultra HD",29,460,54,Cream,true);
        DrawText(g,"120 Hz    /    Direct3D 11",33,530,16,Muted,false);
    }
    void DrawText(Graphics g,string t,int x,int y,float size,Color color,bool bold) {
        using(var f=Face(size,bold))using(var b=new SolidBrush(color))using(var shadow=new SolidBrush(Color.FromArgb(190,0,0,0))){
            g.DrawString(t,f,shadow,S(x+1),S(y+1));g.DrawString(t,f,b,S(x),S(y));
        }
    }
    void OpenMap(){try{Process.Start("explorer.exe","\""+Path.Combine(Game,"Profile","Maps",MapName)+"\"");}catch(Exception x){MessageBox.Show(x.Message,Text);}}
    void SetStatus(string msg,bool ok){status.ForeColor=ok?C("AAC9A3"):Gold;status.Text=msg;}
    string CheckFiles(){
        string[] names={"genonline_zerohour.exe","KT120Game.exe","KT120Defcon.exe","SDL3.dll","CrashReportHandler.exe","data\\genonline_zerohour@2026.12.5.gpk","Profile\\Maps\\"+MapName+"\\map.ini","Profile\\Maps\\"+MapName+"\\"+MapName+".map","Profile\\Maps\\"+MapName+"\\"+MapName+".tga"};
        var list=File.ReadAllLines(Path.Combine(Root,"Client.sha256"));
        using(SHA256 hash=SHA256.Create()){
            foreach(string f in names){
                string path=Path.Combine(Game,f);
                if(!File.Exists(path))return "Missing file   "+Path.GetFileName(f);
                string expected;
                using(var stream=File.OpenRead(path))expected=BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","").ToLowerInvariant()+"  "+f;
                if(Array.IndexOf(list,expected)<0)return "File differs from tested build   "+Path.GetFileName(f);
            }
        }
        return null;
    }
    bool Check(){
        string error;
        try{error=CheckFiles();}catch(Exception x){error=x.Message;}
        bool ok=String.IsNullOrEmpty(error);
        foreach(Button b in launch)b.Enabled=ok;
        SetStatus(ok?"●   Ultra HD client verified":error,ok);
        return ok;
    }
    void RefreshMode(){
        Size r=sizes[resolution.SelectedIndex];
        for(int i=0;i<4;++i){
            bool fit=i==0 || (targets[i]>=r.Width && targets[i]<=3*r.Width && (long)targets[i]*targets[i]*r.Height <= 33177600L*r.Width);
            pick[i].Enabled=fit;
        }
        while(preset>0 && !pick[preset].Enabled)preset--;
        for(int i=0;i<4;i++){
            var b=pick[i]; bool selected=preset==i;
            b.BackColor=selected?Gold:Surface;b.ForeColor=selected?Back:Cream;
            b.FlatAppearance.BorderColor=selected?Gold:C("85503A");
            b.FlatAppearance.MouseOverBackColor=selected?C("F5C57D"):C("583027");
        }
        int w=preset==0?r.Width:targets[preset], h=(int)Math.Round((double)r.Height*w/r.Width);
        summary.Text=w+" × "+h+(preset==0?"   ·   2× MSAA":w==r.Width?"   ·   Native rendering":"   →   "+r.Width+" × "+r.Height+"   ·   Supersampled");
    }
    void StartGame(int mode){
        if(!Check())return;
        if(!preview && (Process.GetProcessesByName("KT120Game").Length>0 || Process.GetProcessesByName("KT120Defcon").Length>0 || Process.GetProcessesByName("genonline_zerohour").Length>0)){MessageBox.Show("Close your running Zero Hour client before starting another session.",Text);return;}
        var r=sizes[resolution.SelectedIndex];
        var psi=new ProcessStartInfo(mode==3?Path.Combine(Game,"KT120Defcon.exe"):Exe,(resolution.SelectedIndex==0?"-fullscreen":"-win")+" -xres "+r.Width+" -yres "+r.Height+" -quickstart"){UseShellExecute=false,WorkingDirectory=Game};
        foreach(var e in new[]{"KT120_FOCUSED_TEST","GGC_BGFX_FRAME_TIMING_PATH","GGC_BGFX_FRAME_TIMING_AFTER","GGC_BGFX_FRAME_TIMING_INTERVAL","GGC_BGFX_SCREENSHOT_INTERVAL","GGC_BGFX_SCREENSHOT_LOGICFRAME","GGC_BGFX_SCREENSHOT_AFTER","GGC_NO_FOCUS","KT_VALIDATE_VIDEO","KT_TEST_PEER","KT_VIDEO_LOG","KT_LOAD_CASE","KT_PLAY_HARBOR","KT_OPEN_LAN","GGC_AUTO_EXIT_SECONDS","GGC_BGFX_SCREENSHOT_PATH"})psi.EnvironmentVariables.Remove(e);
        foreach(var k in new[]{"KT_TEST_DEFCON","GGC_BGFX_RENDER_SCALE","GGC_BGFX_SSAO","GGC_BGFX_MSAA","GGC_BGFX_SHADOWMAP","GGC_BGFX_SHADOW_MODE","GGC_BGFX_RENDERER"})psi.EnvironmentVariables.Remove(k);
        psi.EnvironmentVariables["KT_HD_SCENE"]=targets[preset].ToString();
        psi.EnvironmentVariables["KT_HD_REPORT"]=Path.Combine(Game,"LocalSettings","KT-display.log");
        psi.EnvironmentVariables["GGC_BGFX_SHADOW_FULL_PCF"]="1";
        if(preset==0)psi.EnvironmentVariables["GGC_BGFX_MSAA"]="2";
        if(occlusion.Checked)psi.EnvironmentVariables["GGC_BGFX_SSAO"]="1";
        if(mode==1)psi.EnvironmentVariables["KT_OPEN_LAN"]="1";
        if(mode==2)psi.EnvironmentVariables["KT_PLAY_HARBOR"]="harbor";
        if(preview){
            if(psi.EnvironmentVariables.ContainsKey("KT120_FOCUSED_TEST") || psi.EnvironmentVariables.ContainsKey("KT_OPEN_LAN")!=(mode==1) || psi.EnvironmentVariables.ContainsKey("KT_PLAY_HARBOR")!=(mode==2) || (Path.GetFileName(psi.FileName)=="KT120Defcon.exe")!=(mode==3) || !File.Exists(psi.FileName) || !Directory.Exists(psi.WorkingDirectory))throw new InvalidOperationException();
            if (psi.EnvironmentVariables["KT_HD_SCENE"]!=targets[preset].ToString() ||
               psi.EnvironmentVariables.ContainsKey("GGC_BGFX_SSAO")!=occlusion.Checked ||
               psi.EnvironmentVariables.ContainsKey("GGC_BGFX_MSAA")!=(preset==0) ||
               psi.Arguments.StartsWith("-fullscreen")!=(resolution.SelectedIndex==0))throw new InvalidOperationException();
            verifiedActions|=1<<mode; return;
        }
        try{active=Process.Start(psi);foreach(Button b in launch)b.Enabled=false;SetStatus("●   Zero Hour is running",true);}
        catch(Exception ex){SetStatus("Unable to start the client",false);MessageBox.Show(ex.Message,Text);}
    }
    [STAThread]static int Main(string[] args){
        SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        bool test=args.Length==2 && args[0]=="-preview";
        using(var app=new KT(test)){
            if(test){
                app.ShowInTaskbar=false; app.Opacity=0; app.StartPosition=FormStartPosition.Manual;app.Location=new Point(-6000,-6000);
                app.Show();Application.DoEvents();app.PerformLayout();
                using(var bmp=new Bitmap(app.Width,app.Height)){app.DrawToBitmap(bmp,new Rectangle(0,0,app.Width,app.Height));bmp.Save(args[1]);}
                int tested=0;
                for(int display=0;display<app.sizes.Count;display++){
                    app.resolution.SelectedIndex=display;
                    for(int k=0;k<4;k++){
                        if(!app.pick[k].Enabled) continue;
                        app.preset=k;app.RefreshMode();
                        for(int ao=0;ao<2;ao++){
                            app.occlusion.Checked=ao==1;app.verifiedActions=0;
                            foreach(Button button in app.launch)button.PerformClick();
                            if(app.verifiedActions!=15)return 3;
                            tested+=4;
                        }
                    }
                }
                Console.WriteLine("Checked {0} mode combinations",tested);
                return app.Check()&&app.verifiedActions==15?0:2;
            }
            Application.Run(app);return 0;
        }
    }
}

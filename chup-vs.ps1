New-Item -ItemType Directory -Force vs | Out-Null
Start-Transcript vs/log.txt
$root = (Get-Location).Path
& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -prerelease -property displayName
try { Set-DisplayResolution -Width 1600 -Height 900 -Force } catch { "res: $_" }
New-Item -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize' -Force | Out-Null
Set-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize' AppsUseLightTheme 1
# mở từ thư mục thường, giống khi tải ZIP
$src='D:\QuanLyRapChieuPhim'; New-Item -ItemType Directory $src | Out-Null
Copy-Item "$root\RapChieuPhim.*","$root\*.sln","$root\README.md" $src -Recurse
@'
<UserSettings><ApplicationIdentity version="18.0"/><ToolsOptions/><Category name="Environment_Group" RegisteredName="Environment_Group"><Category name="Environment_FontsAndColors" Category="{1EDA5DD4-927A-43a7-810E-7FD247D0DA1D}" Package="{DA9FB551-C724-11d0-AE1F-00A0C90FFFC3}" RegisteredName="Environment_FontsAndColors" PackageName="Visual Studio Environment Package"><PropertyValue name="Version">2</PropertyValue><FontsAndColors Version="2.0"><Theme Id="{DE3DBBCD-F642-433C-8353-8F1DF4370ABA}"/></FontsAndColors></Category></Category></UserSettings>
'@ | Set-Content D:\sang.vssettings -Encoding UTF8
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public class Chuot { [DllImport("user32.dll")] public static extern bool SetCursorPos(int x,int y); [DllImport("user32.dll")] public static extern void mouse_event(uint f,uint x,uint y,uint d,int e); public static void Bam(int x,int y){SetCursorPos(x,y);System.Threading.Thread.Sleep(300);mouse_event(2,0,0,0,0);mouse_event(4,0,0,0,0);} }
[ComImport, Guid("00000016-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IMF { [PreserveSig] int HandleInComingCall(int a, IntPtr b, int c, IntPtr d); [PreserveSig] int RetryRejectedCall(IntPtr a, int b, int c); [PreserveSig] int MessagePending(IntPtr a, int b, int c); }
public class MF : IMF { [DllImport("Ole32.dll")] static extern int CoRegisterMessageFilter(IMF n, out IMF o);
 public static void Reg(){ IMF o; CoRegisterMessageFilter(new MF(), out o);} 
 public int HandleInComingCall(int a, IntPtr b, int c, IntPtr d){return 0;} public int RetryRejectedCall(IntPtr a,int b,int c){ return c==2?200:-1;} public int MessagePending(IntPtr a,int b,int c){return 2;} }
"@
[MF]::Reg()
function Anh($n) { $b=[System.Windows.Forms.Screen]::PrimaryScreen.Bounds; $i=New-Object System.Drawing.Bitmap $b.Width,$b.Height; $g=[System.Drawing.Graphics]::FromImage($i); $g.CopyFromScreen(0,0,0,0,$i.Size); $i.Save("$root\vs\$n.png"); $g.Dispose(); $i.Dispose(); "anh $n $($b.Width)x$($b.Height)" }
$dte=$null
foreach($v in '18.0','17.0'){ try { $dte = New-Object -ComObject "VisualStudio.DTE.$v"; "DTE $v"; break } catch { "$v $_" } }
Start-Sleep 20
$dte.UserControl = $true; $dte.MainWindow.Visible = $true; $dte.MainWindow.WindowState = 1
"$($dte.Name) $($dte.Version) $($dte.Edition)"
try { $dte.ExecuteCommand("Tools.ImportandExportSettings","/import:D:\sang.vssettings") } catch { "theme $_" }
Start-Sleep 8
$dte.Solution.Open("$src\QuanLyRapChieuPhim.sln")
Start-Sleep 60
Anh '00-mo'
try { $dte.ExecuteCommand('Window.CloseAllDocuments') } catch { "$_" }
try { $dte.Windows.Item('{34E76E81-EE4A-11D0-AE2E-00A0C90FFFC3}').Close() } catch { "out $_" }
try { $dte.ExecuteCommand('View.SolutionExplorer') } catch { "se $_" }
Start-Sleep 3
$k=0
$ds = @(
 @('RapChieuPhim.Entities\Phim.cs','using System',0), @('RapChieuPhim.DAL\PhimDal.cs','using Micro',0),
 @('RapChieuPhim.Business\QuayVeService.cs','public async Task GhiNhanVeAsync',2), @('RapChieuPhim.Business\QuayVeService.cs','if (thaoTac == ThaoTacVe.HuyDat)',1),
 @('RapChieuPhim.View\Program.cs','var services',1), @('RapChieuPhim.View\UcPhim.cs','private void btnSua_Click',1),
 @('RapChieuPhim.View\UcLichChieu.cs','private void btnSua_Click',1), @('RapChieuPhim.View\UcDoanhThu.cs','protected override async Task TaiDuLieuAsync',1),
 @('RapChieuPhim.View\UcPhong.cs','private async void btnLuu_Click',1), @('RapChieuPhim.View\FrmQuayVe.cs','private void HienThiGhe()',1),
 @('RapChieuPhim.View\FrmQuayVe.cs','if (thaoTac == ThaoTacVe.Ban ||',1),
 @('RapChieuPhim.Business\XuLyChuoi.cs','namespace',0), @('RapChieuPhim.Business\DoanhThuService.cs','public async Task<List<DongDoanhThu>>',1), @('RapChieuPhim.Business\KiemTraDuLieu.cs','internal static class',2))
function Mo($d) {
  $w=$dte.ItemOperations.OpenFile("$src\$($d[0])",'{7651A703-06E5-11D1-8EBD-00A0C90F26EA}'); $w.Activate(); Start-Sleep 4
  $dong=1; $i=0; foreach($l in [IO.File]::ReadAllLines("$src\$($d[0])")) { $i++; if($l.Contains($d[1])) { $dong=$i; break } }
  $dong=[Math]::Max(1,$dong-$d[2]); $dte.ActiveDocument.Selection.GotoLine($dong,$false); Start-Sleep 1
  try { $dte.ExecuteCommand('Edit.ScrollLineTop') } catch { "scroll $_" }
  try { $dte.ExecuteCommand('SolutionExplorer.SyncWithActiveDocument'); $w.Activate() } catch { "sync $_" } }
foreach($d in $ds) { $k++
  try { Mo $d; if($k -eq 1){ Start-Sleep 20; [Chuot]::Bam(1575,161); Start-Sleep 2 }; [Chuot]::SetCursorPos(900,890) | Out-Null; Start-Sleep 7
    Anh ('{0:00}-{1}' -f $k,[IO.Path]::GetFileNameWithoutExtension($d[0])) } catch { "$($d[0]) $_" } }
try { Set-DisplayResolution -Width 1920 -Height 1080 -Force } catch {}
Start-Sleep 5
Mo $ds[2]; Start-Sleep 6; Anh '30-cay-1'
Mo @('RapChieuPhim.View\UcQuanLy.cs','namespace',0); Start-Sleep 6; Anh '31-cay-2'
foreach($f in 'UcPhim','FrmChinh') { try { $w=$dte.ItemOperations.OpenFile("$src\RapChieuPhim.View\$f.cs",'{7651A702-06E5-11D1-8EBD-00A0C90F26EA}'); $w.Activate(); Start-Sleep 45; Anh "20-designer-$f" } catch { "designer $f $_" } }
try { $dte.Quit() } catch {}
Stop-Transcript
exit 0

New-Item -ItemType Directory -Force vs | Out-Null
Start-Transcript vs/log.txt
$root = (Get-Location).Path
& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -prerelease -property displayName
try { Set-DisplayResolution -Width 1920 -Height 1080 -Force } catch { "res: $_" }
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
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
$dte.Solution.Open("$root\QuanLyRapChieuPhim.sln")
Start-Sleep 60
Anh '00-mo'
try { $dte.ExecuteCommand('View.SolutionExplorer') } catch { "se $_" }
Start-Sleep 3
$k=0
foreach($f in 'RapChieuPhim.Entities\Phim.cs','RapChieuPhim.Entities\Ve.cs','RapChieuPhim.DAL\PhimDal.cs','RapChieuPhim.DAL\RapDbContext.cs','RapChieuPhim.Business\QuayVeService.cs','RapChieuPhim.Business\LichChieuService.cs','RapChieuPhim.View\Program.cs','RapChieuPhim.View\UcPhim.cs','RapChieuPhim.View\UcLichChieu.cs','RapChieuPhim.View\UcDoanhThu.cs','RapChieuPhim.View\UcPhong.cs','RapChieuPhim.View\FrmQuayVe.cs') {
  $k++
  try { $w=$dte.ItemOperations.OpenFile("$root\$f",'{7651A703-06E5-11D1-8EBD-00A0C90F26EA}'); $w.Activate(); Start-Sleep 4
    try { $dte.ExecuteCommand('SolutionExplorer.SyncWithActiveDocument'); $w.Activate() } catch { "sync $_" }
    Start-Sleep $(if($k -eq 1){25}else{6}); Anh ('{0:00}-{1}' -f $k,[IO.Path]::GetFileNameWithoutExtension($f)) } catch { "$f $_" }
}
foreach($f in 'UcPhim','FrmChinh') { try { $w=$dte.ItemOperations.OpenFile("$root\RapChieuPhim.View\$f.cs",'{7651A702-06E5-11D1-8EBD-00A0C90F26EA}'); $w.Activate(); Start-Sleep 45; Anh "20-designer-$f" } catch { "designer $f $_" } }
try { $dte.Quit() } catch {}
Stop-Transcript
exit 0

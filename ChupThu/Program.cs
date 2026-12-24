using System.Reflection; using Microsoft.EntityFrameworkCore; using RapChieuPhim.Business; using RapChieuPhim.DAL; using RapChieuPhim.View; using RapChieuPhim.Entities;
static class P {
 static T F<T>(object o,string n)=>(T)o.GetType().GetField(n,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o)!;
 static void Anh(Control c,string n){ using var b=new Bitmap(c.Width,c.Height); c.DrawToBitmap(b,new Rectangle(0,0,c.Width,c.Height)); b.Save("anh/"+n+".png"); Console.WriteLine(n); }
 static void Click(Control u,string n)=>F<Button>(u,n).PerformClick();
 [STAThread] static int Main(){
  Directory.CreateDirectory("anh"); Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
  var o=new DbContextOptionsBuilder<RapDbContext>().UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Chup;Integrated Security=True;TrustServerCertificate=True").Options;
  IRapService s=new RapService(()=>new RapDal(new RapDbContext(o)));
  Task.Run(async()=>{ await s.KhoiTaoAsync(); foreach(var (t,m) in new[]{("Chuyến tàu đêm",90),("Mùa hè năm ấy",120),("Bí mật ngọn hải đăng",105),("Đường về phố cũ",98)}) await s.LuuPhimAsync(null,t,m);
   await s.TaoPhongAsync("Phòng 01",5,8); await s.TaoPhongAsync("Phòng 02",6,10); await s.TaoPhongAsync("Phòng VIP",3,6);
   var p=await s.LayPhimAsync(); var r=await s.LayPhongAsync(); var d=DateTime.Today.AddDays(1).AddHours(18); int k=0; foreach(var x in p){ await s.XepSuatAsync(x.Id,r[k%3].Id,d.AddMinutes(k*45)); await s.XepSuatAsync(x.Id,r[(k+1)%3].Id,d.AddDays(1).AddMinutes(k*45)); k++; }
   var l=await s.LayLichAsync(); int n=0; foreach(var x in l){ var g=await s.LayGheTheoSuatAsync(x.Id); for(int i=0;i<4+n%3;i++) await s.GhiNhanVeAsync(x.Id,g[i].GheId,null,ThaoTacVe.Ban,"",n%2==0?70000:90000); n++; }
   var g0=await s.LayGheTheoSuatAsync(l[0].Id); await s.GhiNhanVeAsync(l[0].Id,g0[4].GheId,null,ThaoTacVe.Dat,"An",70000); await s.GhiNhanVeAsync(l[0].Id,g0[5].GheId,null,ThaoTacVe.Dat,"Bình",70000); await s.XepSuatAsync(p[0].Id,r[0].Id,d.AddDays(3)); await s.XuatDoanhThuAsync("anh/doanhthu.xlsx"); }).Wait();
  UcPhim a=new(s); UcPhong b=new(s); UcLichChieu c=new(s); UcDoanhThu e=new(s); var f=new FrmChinh(s,a,b,c,e); Exception? loi=null;
  f.Shown+=async(_,_)=>{ try{ var t=F<TabControl>(f,"tabQuanLy"); await Task.Delay(4000); Click(a,"btnSua"); Anh(f,"b1");
    t.SelectedIndex=1; await Task.Delay(1500); Anh(f,"b4");
    var ph=(Phong)F<DataGridView>(b,"dgvPhong").Rows[0].DataBoundItem!; var so=(Form)Activator.CreateInstance(typeof(FrmChinh).Assembly.GetType("RapChieuPhim.View.FrmSoDoGhe")!,ph,await s.LayGheAsync(ph.Id))!; so.Show(); await Task.Delay(700); Anh(so,"b4b"); so.Close();
    t.SelectedIndex=2; await Task.Delay(1500); Anh(f,"b2"); t.SelectedIndex=3; await Task.Delay(1500); Anh(f,"b3");
    var ds=await s.LayLichAsync(); var q=(Form)Activator.CreateInstance(typeof(FrmChinh).Assembly.GetType("RapChieuPhim.View.FrmQuayVe")!,s,ds[0])!; q.Show(); await Task.Delay(1500); var gv=F<DataGridView>(q,"bang"); gv.CurrentCell=gv.Rows[4].Cells[0]; if(F<TextBox>(q,"ten").Text!="An"||!F<Button>(q,"ban").Enabled||F<Button>(q,"dat").Enabled) throw new Exception("A5 sai"); Anh(q,"b5"); gv.CurrentCell=gv.Rows[6].Cells[0]; if(F<TextBox>(q,"ten").Text!=""||!F<Button>(q,"dat").Enabled||F<Button>(q,"huy").Enabled) throw new Exception("A7 sai"); Anh(q,"b6"); foreach(var (tk,sl) in new[]{("bình",1),("a1",1),("đã đặt",2),(" TRỐNG ",34),("",40)}){ F<TextBox>(q,"tim").Text=tk; await Task.Delay(200); if(gv.RowCount!=sl) throw new Exception("tim ve "+tk+" ra "+gv.RowCount); } if(!F<Label>(q,"thongBao").Text.Contains("34 trống, 2 đã đặt, 4 đã bán")) throw new Exception("dem ghe");
    if(!F<Label>(e,"lblTong").Text.Contains("39 vé")) throw new Exception("tong "+F<Label>(e,"lblTong").Text); q.Close();
   }catch(Exception x){loi=x;} f.Close(); };
  Application.Run(f); if(loi!=null){Console.WriteLine("::error::"+loi.ToString().Replace("\r","").Replace("\n"," | ")); return 1;} return 0; } }

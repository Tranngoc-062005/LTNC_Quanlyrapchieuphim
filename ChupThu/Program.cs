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
  Task.Run(async()=>{ await s.KhoiTaoAsync(); await s.LuuPhimAsync(null,"Chuyến tàu đêm",90); await s.LuuPhimAsync(null,"Mùa hè năm ấy",120); await s.TaoPhongAsync("Phòng 01",3,4); await s.TaoPhongAsync("Phòng 02",5,8);
   var p=await s.LayPhimAsync(); var r=await s.LayPhongAsync(); var d=DateTime.Today.AddDays(1).AddHours(18); await s.XepSuatAsync(p[0].Id,r[0].Id,d); await s.XepSuatAsync(p[1].Id,r[1].Id,d.AddDays(1));
   var l=await s.LayLichAsync(); var g=await s.LayGheTheoSuatAsync(l[0].Id); await s.GhiNhanVeAsync(l[0].Id,g[0].GheId,null,ThaoTacVe.Ban,"",70000); await s.GhiNhanVeAsync(l[0].Id,g[1].GheId,null,ThaoTacVe.Dat,"An",70000);}).Wait();
  UcPhim a=new(s); UcPhong b=new(s); UcLichChieu c=new(s); UcDoanhThu e=new(s); var f=new FrmChinh(s,a,b,c,e); Exception? loi=null;
  f.Shown+=async(_,_)=>{ try{ var t=F<TabControl>(f,"tabQuanLy"); await Task.Delay(4000); Anh(f,"1-phim");
    F<TextBox>(a,"txtTuKhoa").Text="mùa"; Click(a,"btnTim"); await Task.Delay(1000); if(F<DataGridView>(a,"dgvPhim").RowCount!=1) throw new Exception("tim phim"); Click(a,"btnSua"); Anh(f,"2-phim-tim");
    F<TextBox>(a,"txtTenPhim").Text="Mùa hè năm ấy 2"; Click(a,"btnLuu"); await Task.Delay(1000); if(((Phim)F<DataGridView>(a,"dgvPhim").Rows[0].DataBoundItem!).TenPhim!="Mùa hè năm ấy 2") throw new Exception("sua phim");
    t.SelectedIndex=1; await Task.Delay(1500); Click(b,"btnSua"); Anh(f,"3-phong");
    t.SelectedIndex=2; await Task.Delay(1500); var gl=F<DataGridView>(c,"dgvLich"); gl.CurrentCell=gl.Rows[1].Cells[0]; Click(c,"btnSua"); F<DateTimePicker>(c,"dtpBatDau").Value=DateTime.Today.AddDays(3).AddHours(20); Click(c,"btnLuu"); await Task.Delay(1500);
    if(((DongLichChieu)gl.Rows[1].DataBoundItem!).BatDau!=DateTime.Today.AddDays(3).AddHours(20)) throw new Exception("sua suat");
    F<TextBox>(c,"txtTuKhoa").Text="mùa"; Click(c,"btnTim"); await Task.Delay(1000); if(gl.RowCount!=1) throw new Exception("loc lich"); Anh(f,"4-lich"); Click(c,"btnBoLoc"); await Task.Delay(1000);
    t.SelectedIndex=3; await Task.Delay(1500); Anh(f,"5-doanh-thu"); f.Size=f.MinimumSize; t.SelectedIndex=2; await Task.Delay(1500); Anh(f,"6-lich-nho");
    var q=(Form)Activator.CreateInstance(typeof(FrmChinh).Assembly.GetType("RapChieuPhim.View.FrmQuayVe")!,s,(DongLichChieu)gl.Rows[0].DataBoundItem!)!; q.Show(); await Task.Delay(1500); Anh(q,"7-quay-ve"); F<TextBox>(q,"tim").Text="an"; await Task.Delay(300); Console.WriteLine("loc ve: "+F<DataGridView>(q,"bang").RowCount); Anh(q,"8-tim-ve"); q.Close();
   }catch(Exception x){loi=x;} f.Close(); };
  Application.Run(f); if(loi!=null){Console.WriteLine("::error::"+loi.ToString().Replace("\r","").Replace("\n"," | ")); return 1;} return 0; } }

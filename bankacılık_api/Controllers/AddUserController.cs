using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using bankacılık_api.Models;



namespace bankacılık_api.Controllers
{


    //Conterrler için API control olduğunu belirtir
    [ApiController]


    //Controller’ın URL adresini belirler.
    //[controller] yazınca sınıf adındaki "Controller" kelimesi atılır ve kalan ad URL olarak kullanılır
    [Route("[controller]")]

    public class AddUserController : ControllerBase
    {

        static string connstr = "server=localhost;database=deneme;user=root;password=3uyiggzm;";




        // mevcut hesap numaralarını listeler
        List<int> no_lar(string connstr, string query)
        {
            var mevcut_hesaplar = new List<int>();
            using (MySqlConnection conn = new MySqlConnection(connstr))
            {
                conn.Open();
                var cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                // tabloyu satır satır okur
                while (reader.Read())
                {
                    mevcut_hesaplar.Add((int)reader[0]);
                }
            }

            return mevcut_hesaplar;
        }

        // mapping tablosu hariç ekleme yapılabilen diğer tablolara veriyi ekler eklenen verinin id sini verir
        public int kullanıcı_ekle(string request)
        {
            using (var conn = new MySqlConnection(connstr))
            {
                conn.Open();

                // 1) Veri ekleme + ID alma
                string sql = $"{request} ; SELECT LAST_INSERT_ID();";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    // ExecuteScalar ile ID'yi alıyoruz
                    int lastId = Convert.ToInt32(cmd.ExecuteScalar());

                    Console.WriteLine("Eklenen ID: " + lastId);
                    return lastId;
                }
            }
        }

        // her türlü tabloya ekleme , güncelleme , silme yapar işlemden kaç satır etkilenirse sayısını döndürür
        public int veri_düzenle(string query)
        {
            using (var conn = new MySqlConnection(connstr))
            {
                conn.Open();

                using (var cmd = new MySqlCommand(query, conn))
                {

                    int etkilenen = cmd.ExecuteNonQuery();

                    return etkilenen;
                }
            }
        }

        // rastgele tamsayı verir
        public int RandomInt(int min, int max)
        {
            var rnd = new Random();
            return rnd.Next(min, max);

        }

        // istenen hesap bilgilerini döndürür
        account_table? hesap_inf(string connstr, string query)
        {

            using (MySqlConnection conn = new MySqlConnection(connstr))
            {
                conn.Open();
                var cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();


                if (reader.Read())
                {
                    var mevcut_hesap = new account_table()
                    {
                        id = (int)reader["id"],
                        money = (int)reader["money"],
                        account_number = (int)reader["account_number"],
                        IBAN = (int)reader["IBAN"],
                        password = reader["password"].ToString()
                    };

                    return mevcut_hesap;
                }

            }

            return null;
        }







        // yeni kullanıcı bilgilerini ilgili tablolara ekler
        [HttpPost("add")]
        public IActionResult AddUser([FromBody] save_user yeniUser)
        {
            int user_id = kullanıcı_ekle($"INSERT INTO users (name, surname, birthday , tc_no , phone_number ) VALUES ('{yeniUser.name}','{yeniUser.surname}','{yeniUser.birthday}',{yeniUser.tc_no},{yeniUser.phone_number})");
            int account_id = kullanıcı_ekle($"INSERT INTO accounts_information (money, account_number, IBAN , password ) VALUES (0,{yeniUser.account_number},{RandomInt(10000, 999999999)},'{yeniUser.password}')");

            veri_düzenle($"INSERT INTO mapping (user_id , account_id ) VALUES ({user_id},{account_id})");

            return Ok("ekleme başarılı");
        }


        // client den gelen hesap numarası isteği için client e benzersiz hesap numarası verir
        [HttpGet("accountNumber_info")]
        public IActionResult GetHesapInfo()
        {
            List<int> hesaplar = no_lar(connstr, "SELECT account_number FROM accounts_information");

            int hesap = RandomInt(11111111, 999999999);

            while (hesaplar.Contains(hesap))
            {
                hesap = RandomInt(11111111, 99999999);
            }

            accountNumber veri = new accountNumber { numara = hesap };
            // Console.WriteLine(hesap);
            return Ok(veri);


        }


        // client den gelen hesap no ve şifreye göre ilgili hesabın bilgilerini client e gönderir
        [HttpGet("login")]
        public IActionResult Getlogin([FromQuery] bank_account hesap_no_ve_şifre)
        {

            int hesap_numarası = hesap_no_ve_şifre.account_number;
            string? şifre = hesap_no_ve_şifre.password;

            string query = $"SELECT * FROM accounts_information WHERE account_number = {hesap_numarası} AND password = {şifre} ";
            account_table? hesap_tablosu = hesap_inf(connstr, query);

            if (hesap_tablosu != null)
                return Ok("İşlem Başarılı.");
            else
                return Ok("Hesap no ya da şifre hatalı");

        }



        // gelen kullanıcı bilgileri isteğini yanıtlar
        [HttpGet("tab_hesapBilgileri")]
        public IActionResult Gettabhesap([FromQuery] bank_account hesap_no_ve_şifre)
        {
            account_table? hesap_tab = hesap_inf(connstr, $"SELECT * FROM accounts_information WHERE account_number ={hesap_no_ve_şifre.account_number}");

            // Console.WriteLine(hesap);
            return Ok(hesap_tab);

        }



        [HttpPost("para_yatir")]
        public IActionResult PatchUser([FromBody] update_money updatedFields)
        {
            using var conn = new MySqlConnection(connstr);
            conn.Open();

            string request = $"UPDATE accounts_information SET money={updatedFields.new_money} WHERE account_number={updatedFields.acc_n} ";


            using var cmd = new MySqlCommand(request, conn);
            int affected = cmd.ExecuteNonQuery();

            if (affected == 0)
                return NotFound("Kullanıcı bulunamadı");

            return Ok("Güncelleme başarılı");
        }



        [HttpPost("para_transferi")]
        public IActionResult PatchUser2([FromBody] transfer_modeli transfer)
        {
            using var conn = new MySqlConnection(connstr);
            conn.Open();

            int gönderen_hesapı = transfer.gönderen_hesap_no;
            int alıcı_hesabı = transfer.alıcı_hesap_no;
            int tra = transfer.transfer_miktarı;


            account_table? alıcı_hesap = hesap_inf(connstr, $"SELECT * FROM accounts_information WHERE account_number={alıcı_hesabı}");
            account_table? verici_hesap = hesap_inf(connstr, $"SELECT * FROM accounts_information WHERE account_number={gönderen_hesapı}");

            int alıcı_güncel_parası = alıcı_hesap.money + tra;
            int verici_güncel_para = verici_hesap.money - tra;

            string request = $"UPDATE accounts_information SET money={alıcı_güncel_parası} WHERE account_number={alıcı_hesabı};" +
            $"UPDATE accounts_information SET money={verici_güncel_para} WHERE account_number={gönderen_hesapı};";

            using var cmd = new MySqlCommand(request, conn);
            int affected = cmd.ExecuteNonQuery();

            if (affected == 0)
                return NotFound("Kullanıcı bulunamadı");

            return Ok("Güncelleme başarılı");
        }


    }
}

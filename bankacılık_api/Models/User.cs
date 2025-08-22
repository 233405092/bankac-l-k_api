namespace bankacılık_api.Models
{

    public class accountNumber
    {
        public int numara { get; set; }
    }

    public class update_money
    {
        public int new_money { get; set; }
        public int acc_n { get; set; }

    }

    public class save_user
    {
        public string? name { get; set; }
        public string? surname { get; set; }
        public string? birthday { get; set; }
        public int tc_no { get; set; }
        public int phone_number { get; set; }
        public string? password { get; set; }
        public int account_number { get; set; }
    }

    public class bank_account
    {
        public int account_number { get; set; }
        public string? password { get; set; }
    }

    public class account_table
    {
        public int id { get; set; }
        public int money { get; set; }
        public int account_number { get; set; }
        public int IBAN { get; set; }
        public string? password { get; set; }
    }

    public class transfer_modeli
    {
        public int gönderen_hesap_no { get; set; }
        public int transfer_miktarı { get; set; }
        public int alıcı_hesap_no { get; set; }
    }






}




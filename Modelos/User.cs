public class User
{
    public int id { get; set; }
    public string name { get; set; }
    public string email { get; set; }
    public string password { get; set; }
    public bool isActive { get; set; }

    //constructor vacio (Instanciador)
    public User()
    {

    }
    /// <summary>
    /// Constructor con parametros
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <param name="isActive"></param>
    public User(int id,
        string name,
        string email,
        string password,
        bool isActive)
    {
        this.id = id;
        this.name = name;
        this.email = email;
        this.password = password;
        this.isActive = isActive;
    }   


}
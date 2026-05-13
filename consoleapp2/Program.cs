HttpClient client = new HttpClient();
var message = client.GetStringAsync("http://fournisseur");
Console.WriteLine(message.Result);

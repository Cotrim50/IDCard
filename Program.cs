using System;
using pt.portugal.eid;

class CartaoCidadaoLeitor
{
    // Atributos principais para funcionalidades do SDK
    PTEID_ReaderSet readerSet = null;
    PTEID_ReaderContext readerContext = null;
    PTEID_EIDCard eidCard = null;
    PTEID_EId eid = null;

    /// <summary>
    /// Inicializa o SDK e configura as variáveis principais
    /// </summary>
    public void Inicializar()
    {
        PTEID_ReaderSet.initSDK();
        readerSet = PTEID_ReaderSet.instance();
        readerContext = readerSet.getReader();
        eidCard = readerContext.getEIDCard();
        eid = eidCard.getID();
    }

    /// <summary>
    /// Liberta o SDK
    /// </summary>
    public void Libertar()
    {
        try
        {
            PTEID_ReaderSet.releaseSDK();
        }
        catch (PTEID_Exception ex)
        {
            Console.WriteLine($"Erro ao libertar SDK: {ex.Message}");
        }
    }

    /// <summary>
    /// Converte a data do formato "DD MM YYYY" para DateTime
    /// </summary>
    private DateTime ParsearDataCartao(string dataNascimento)
    {
        // Remove espaços extras e divide
        string[] partes = dataNascimento.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (partes.Length == 3 &&
            int.TryParse(partes[0], out int dia) &&
            int.TryParse(partes[1], out int mes) &&
            int.TryParse(partes[2], out int ano))
        {
            return new DateTime(ano, mes, dia);
        }

        throw new FormatException($"Formato de data inválido: {dataNascimento}");
    }

    /// <summary>
    /// Verifica se o cidadão é maior de 18 anos
    /// </summary>
    public bool VerificarMaioridade()
    {
        string dataNascimento = eid.getDateOfBirth();

        try
        {
            DateTime nascimento = ParsearDataCartao(dataNascimento);
            DateTime hoje = DateTime.Now;
            int idade = hoje.Year - nascimento.Year;

            if (nascimento.Date > hoje.AddYears(-idade))
            {
                idade--;
            }

            return idade >= 18;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao calcular idade: {ex.Message}");
            return false;
        }
    }

    public void Executar()
    {
        try
        {
            Inicializar();

            string nome = $"{eid.getGivenName()} {eid.getSurname()}";
            string dataNascimento = eid.getDateOfBirth();
            bool ehMaiorDeIdade = VerificarMaioridade();

            Console.WriteLine("✓ Cartão acedido com sucesso!");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Data de Nascimento: {dataNascimento}");
            Console.WriteLine($"É Maior de Idade: {ehMaiorDeIdade}");
        }
        catch (PTEID_ExNoReader)
        {
            Console.WriteLine("✗ Nenhum leitor de cartão encontrado.");
        }
        catch (PTEID_ExNoCardPresent)
        {
            Console.WriteLine("✗ Nenhum cartão inserido no leitor.");
        }
        catch (PTEID_Exception ex)
        {
            Console.WriteLine($"✗ Erro ao aceder ao cartão: {ex.GetMessage()}");
        }
        finally
        {
            Libertar();
        }
    }

    static void Main(string[] args)
    {
        new CartaoCidadaoLeitor().Executar();
    }
}
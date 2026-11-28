using System;
using ApexDrive.models;

namespace ApexDrive.services;

public interface IMarcaService 
{
    List<Marca> ListarMarcas();
    Marca? ObterPorId(int id);
    Marca? BuscarPorNome(string nomeMarca);
    void Adicionar(Marca novamarca);
    bool Atualizar(Marca marcaAtualizado);
    bool RemoverPorId(int id);
}

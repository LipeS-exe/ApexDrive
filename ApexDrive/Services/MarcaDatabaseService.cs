using System;
using ApexDrive.Data;
using ApexDrive.models;
using Microsoft.EntityFrameworkCore;

namespace ApexDrive.services;

public class MarcaDatabaseService : IMarcaService
{
    private AppDbContext _banco;
    public MarcaDatabaseService(AppDbContext _banco)
    {
        this._banco = _banco;
    }

    public List<Marca> ListarMarcas()
    {
        return _banco.Marcas.Include(x => x.Veiculos).ToList();
    }

    public Marca? ObterPorId(int id)
    {
        return _banco.Marcas.Include(x => x.Veiculos).FirstOrDefault(x => x.Id == id);
    }

    public void Adicionar(Marca novamarca)
    {
        _banco.Marcas.Add(novamarca);
        _banco.SaveChanges();
    }

    public bool Atualizar(Marca marcaAtualizado)
    {
        var marca = _banco.Marcas.FirstOrDefault(x => x.Id == marcaAtualizado.Id);

        if (marca is null)
        {
            return false;
        }

        marca.Nome = marcaAtualizado.Nome;
        marca.PaisOrigem = marcaAtualizado.PaisOrigem;
        _banco.SaveChanges();
        return true;
    }

    public bool RemoverPorId(int id)
    {
        var marca = _banco.Marcas.FirstOrDefault(x => x.Id == id);

        if (marca is null)
        {
            return false;
        }
        bool possuirVeiculos = _banco.Veiculos.Any(v => v.MarcaId == id);
        if (possuirVeiculos)
        {
            return false;
        }

        _banco.Marcas.Remove(marca);
        _banco.SaveChanges();
        return true;
            }

    public Marca? BuscarPorNome(string nomeMarca)
    {
        return _banco.Marcas.FirstOrDefault(x => x.Nome.ToLower() == nomeMarca.ToLower());
       
    }
}

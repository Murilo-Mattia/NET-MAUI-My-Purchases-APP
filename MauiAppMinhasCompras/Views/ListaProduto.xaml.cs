using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProduto : ContentPage
{
    ObservableCollection<Produto> lista_produtos = new ObservableCollection<Produto>();

    public ListaProduto()
    {
        InitializeComponent();
        lst_produtos.ItemsSource = lista_produtos;
        CarregarProdutos();
    }

    private async void BtnCategorias_Clicked(object sender, EventArgs e)
    {
        string acao = await DisplayActionSheet(
            "Filtrar por categoria",
            "Cancelar",
            null,
            "Todos",
            "Alimentos",
            "Higiene",
            "Limpeza"
        );

        if (acao == "Cancelar" || acao == null)
            return;

        var produtos = await App.Db.GetAll();

        lista_produtos.Clear();

        foreach (var item in produtos)
        {
            if (acao == "Todos" || item.Categoria == acao)
                lista_produtos.Add(item);
        }
    }

    private async void ToolbarItem_Relatorio(object sender, EventArgs e)
    {
        var produtos = await App.Db.GetAll();

        var grupos = produtos
            .GroupBy(p => p.Categoria)
            .Select(g => new
            {
                Categoria = g.Key,
                Total = g.Sum(p => p.Total)
            });

        string mensagem = "";

        foreach (var item in grupos)
        {
            mensagem += $"{item.Categoria}: {item.Total:C}\n";
        }

        await DisplayAlert("Relatório por Categoria", mensagem, "OK");
    }

    private async void CarregarProdutos()
    {
        try
        {
            var produtos = await App.Db.GetAll();

            lista_produtos.Clear();

            foreach (var item in produtos)
                lista_produtos.Add(item);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private async void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            string q = e.NewTextValue;

            var produtos = string.IsNullOrWhiteSpace(q)
                ? await App.Db.GetAll()
                : await App.Db.Search(q);

            lista_produtos.Clear();

            foreach (var item in produtos)
                lista_produtos.Add(item);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void lst_produtos_Refreshing(object sender, EventArgs e)
    {
        CarregarProdutos();
        lst_produtos.IsRefreshing = false;
    }

    private async void MenuItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem item = sender as MenuItem;
            Produto produto = item.BindingContext as Produto;

            bool confirm = await DisplayAlert("Confirmar", "Deseja remover o produto?", "Sim", "Não");

            if (confirm)
            {
                await App.Db.Delete(produto.Id);
                lista_produtos.Remove(produto);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private async void lst_produtos_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        try
        {
            if (e.SelectedItem == null)
                return;

            Produto produto = (Produto)e.SelectedItem;

            await Navigation.PushAsync(new EditarProduto(produto));

            lst_produtos.SelectedItem = null;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private async void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NovoProduto());
    }

    private async void ToolbarItem_Clicked_1(object sender, EventArgs e)
    {
        decimal soma = 0;

        foreach (var item in lista_produtos)
            soma += item.Total;

        await DisplayAlert("Total da Compra", $"Total: {soma:C}", "OK");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CarregarProdutos();
    }
}
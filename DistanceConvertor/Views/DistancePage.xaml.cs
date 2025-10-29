using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DistanceConvertor.Views;

namespace DistanceConvertor.Views;

public partial class DistancePage : ContentPage
{
    double KeyValue = 0;
    double dbl_m2f = 3.280839895;
    double dbl_m2i = 39.37007874;
    double dbl_m2mi = 0.00062137119;
    double dbl_m2m = 1;
    double dbl_m2nm = 0.0005399568034557;
    double dbl_m2y = 1.093613298;
    double dbl_m2k = 0.001;
    
    public DistancePage()
    {
        InitializeComponent();
        Title = "Distance Converter";

        ToolbarItem tbi = new ToolbarItem();
        tbi.Text = "About";
        this.ToolbarItems.Add(tbi);
        tbi.Clicked += delegate
        {
            Navigation.PushAsync(new AboutPage());          
        };

    }

    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtFeet.Text = "";
        txtInches.Text = "";
        txtMeters.Text = "";
        txtYard.Text = "";
        txtMiles.Text = "";
        txtNautical.Text = "";
        txtKilometers.Text = "";

    }

    private void Convert_OnClicked(object sender, EventArgs e)
    {
        txtFeet.Text = (KeyValue * dbl_m2f).ToString("g9");
        txtInches.Text = (KeyValue * dbl_m2i).ToString("g9");;
        txtMeters.Text = (KeyValue * dbl_m2m).ToString("g9");;
        txtYard.Text = (KeyValue * dbl_m2y).ToString("g9");;
        txtMiles.Text = (KeyValue * dbl_m2mi).ToString("g9");;
        txtNautical.Text = (KeyValue * dbl_m2f).ToString("g9");;
        txtKilometers.Text = (KeyValue * dbl_m2nm).ToString("g9");;
    }

    private void TxtMeters_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2m
        double dblNumber;
        var isValid = double.TryParse(txtMeters.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2m;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtInches_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2i
        double dblNumber;
        var isValid = double.TryParse(txtInches.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2i;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtFeet_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2f
        double dblNumber;
        var isValid = double.TryParse(txtFeet.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2f;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtYard_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2y
        double dblNumber;
        var isValid = double.TryParse(txtYard.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2y;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtMiles_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2Mi
        double dblNumber;
        var isValid = double.TryParse(txtMiles.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2mi;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtNautical_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2N
        double dblNumber;
        var isValid = double.TryParse(txtNautical.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2nm;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtKilometers_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2K
        double dblNumber;
        var isValid = double.TryParse(txtKilometers.Text, out dblNumber);
        if (isValid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_m2k;
        }
        else
        {
            KeyValue = 0;
        }
    }
}
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OddsCalculator.aspx.cs" Inherits="VaryOddsWithRiskFormula.OddsCalculator1" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Odds Percentage Calculator</title>

    <style>
        body{
            font-family: Arial;
            background:#f7f9fc;
        }

        .card{
            width:600px;
            margin:30px auto;
            background:white;
            padding:25px;
            border-radius:10px;
            box-shadow:0 5px 18px rgba(0,0,0,0.15);
        }

        h2{
            margin-top:0;
            text-align:center;
        }

        label{
            font-weight:bold;
        }

        input[type=text]{
            width:100%;
            padding:8px;
            margin-top:5px;
            margin-bottom:10px;
            border-radius:5px;
            border:1px solid #ccc;
        }

        .btn{
            background:#007bff;
            color:white;
            padding:10px 18px;
            border:none;
            border-radius:5px;
            cursor:pointer;
        }

        .btn:hover{
            background:#0056b3;
        }

        .row{
            display:flex;
            gap:20px;
        }

        .col{
            width:50%;
        }

        .result{
            margin-top:15px;
            padding:12px;
            background:#e9f5ff;
            border-radius:6px;
            font-size:16px;
        }

        .error{
            color:red;
            font-weight:bold;
        }

    </style>
</head>

<body>
<form runat="server">
<div class="card">

    <h2>Odds Percentage Calculator</h2>

    <div class="row">
        <div class="col">
            <label>Enter Decimal Odds</label>
            <asp:TextBox ID="txtDecimal" runat="server" OnTextChanged="txtDecimal_TextChanged" />
        </div>

        <div class="col">
            <label>Enter American Odds</label>
            <asp:TextBox ID="txtAmerican" runat="server" OnTextChanged="txtAmerican_TextChanged" />
        </div>
    </div>

    <label>Enter Percentage (%)</label>
    <asp:TextBox ID="txtPercent" runat="server" OnTextChanged="txtPercent_TextChanged" />

    <asp:RadioButtonList ID="rblDirection" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rblDirection_SelectedIndexChanged">
        <asp:ListItem Selected="True" Value="+">Increase</asp:ListItem>
        <asp:ListItem Value="-">Decrease</asp:ListItem>
    </asp:RadioButtonList>

    <asp:Button ID="btnCalculate" runat="server" Text="Calculate" CssClass="btn"
        OnClick="btnCalculate_Click" />

    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>

    <div class="result">
        <b>Updated Decimal:</b>
        <asp:Label ID="lblDecimalResult" runat="server" /><br />

        <b>Updated American:</b>
        <asp:Label ID="lblAmericanResult" runat="server" />
    </div>

</div>
</form>
</body>
</html>

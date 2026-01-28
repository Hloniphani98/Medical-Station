<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReturnToWork.aspx.cs" Inherits="AMSAMedi.WebForm1" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Return to Work Plan</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 0;
            background-color: #fff;
        }

        .container {
            width: 80%;
            margin: 20px auto;
            border: 1px solid black;
            padding: 20px;
        }

        .header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
        }

        .header img {
            height: 50px;
        }

        .form-table {
            width: 100%;
            border-collapse: collapse;
        }

        .form-table td {
            border: 1px solid black;
            padding: 8px;
            vertical-align: top;
        }

        .form-table td span {
            display: inline-block;
            margin-bottom: 5px;
        }

        .section-title {
            margin: 10px 0;
            font-weight: bold;
            text-decoration: underline;
        }

        textarea {
            width: 100%;
            height: 80px;
            border: 1px solid black;
            resize: none;
        }

        .signature-section {
            margin-top: 20px;
        }

        .signature-table {
            width: 100%;
            border-collapse: collapse;
        }

        .signature-table td {
            border: 1px solid black;
            padding: 8px;
        }

        .footer {
            margin-top: 20px;
            font-size: 12px;
            text-align: right;
        }
    </style>
</head>
<body>
    <div class="container">
        <div class="header">
            <h2>Return to Work Plan</h2>
            <img src="https://via.placeholder.com/150" alt="ArcelorMittal Logo">
        </div>

        <table class="form-table">
            <tr>
                <td>Employee</td>
                <td></td>
                <td>Employee No.</td>
                <td></td>
            </tr>
            <tr>
                <td>Job Title</td>
                <td></td>
                <td>Supervisor</td>
                <td></td>
            </tr>
            <tr>
                <td>Section</td>
                <td></td>
                <td>Contact No. (Home)</td>
                <td></td>
            </tr>
            <tr>
                <td>Division</td>
                <td></td>
                <td>Contact No. (Work)</td>
                <td></td>
            </tr>
            <tr>
                <td>Booked Off Duty From</td>
                <td></td>
                <td>To</td>
                <td></td>
            </tr>
        </table>

        <div class="section-title">Duties</div>
        <textarea></textarea>

        <div class="section-title">Considerations/Restrictions</div>
        <textarea></textarea>

        <div class="section-title">Specific Duties to be Avoided</div>
        <textarea></textarea>

        <table class="form-table">
            <tr>
                <td>Hours/Days of Work</td>
                <td></td>
            </tr>
            <tr>
                <td>Commencement Date</td>
                <td></td>
            </tr>
            <tr>
                <td>Length of Programme</td>
                <td></td>
            </tr>
            <tr>
                <td>Review Dates</td>
                <td></td>
            </tr>
        </table>

        <div class="section-title">General Comments</div>
        <textarea></textarea>

        <div class="signature-section">
            <table class="signature-table">
                <tr>
                    <td>Employee</td>
                    <td></td>
                </tr>
                <tr>
                    <td>Supervisor</td>
                    <td></td>
                </tr>
                <tr>
                    <td>Rehabilitation Co-Ordinator</td>
                    <td></td>
                </tr>
                <tr>
                    <td>Occupational Medical Practitioner</td>
                    <td></td>
                </tr>
                <tr>
                    <td>Treating Doctor</td>
                    <td></td>
                </tr>
                <tr>
                    <td>Union Representative</td>
                    <td></td>
                </tr>
                <tr>
                    <td>HR Consultant</td>
                    <td></td>
                </tr>
                <tr>
                    <td>Date</td>
                    <td></td>
                </tr>
            </table>
        </div>

        <div class="footer">
            Designed and printed at Repro, Vanderbijlpark Works, Tel: 016 889 2944
        </div>
    </div>
</body>
</html>

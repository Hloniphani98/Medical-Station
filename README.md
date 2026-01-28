The AMSA Medical Station Web Application is designed on a three-tier architecture.
At the presentation layer, medical staff access the system through OpenText xECM, which serves as the centralized content management and access gateway.  The application is hosted on Internet Information Services (IIS) running on a Windows Server (AMSA - Prod (CS Frontend Server 2 - 10.41.20.7)), where the web interface is delivered as an ASP.NET application. 

The application layer is built using ASP.NET Framework 4.5, which provides the core business logic and delivering interactive web forms. This layer manages patient details, medical records and printing medical certificates. It also integrates with custom application AMSA Med Transport. 

At the data layer, all information—including patient details, medical records are securely stored in a Microsoft SQL Server database (OTCS). The database employs encryption at rest and in transit, while role-based access ensures that sensitive data is protected in compliance with POPIA regulations. 

The solution is deployed under IIS as the AMSAMedical application within the default website, with the deployment path at C:\inetpub\wwwroot\AMSAMedical. For security, all communication between clients and the web application is enforced over HTTPS with TLS 1.2 or higher. IIS is configured to restrict access to specific IP ranges if required, and the application web.config file is secured with encrypted connection strings. Additionally, Windows Server hardening and regular patching form part of the operational safeguards.

# Receive SMS with ASP.NET Core MVC and Vonage

This repository accompanies the updated Vonage tutorial for receiving SMS with ASP.NET Core MVC. Follow the blog post for the webhook implementation and walkthrough:

* [How to Receive SMS Messages with ASP.NET MVC Framework](https://vonage.dev/49shHBs)

This sample builds on the setup from the outbound-SMS tutorial. For that walkthrough and its companion application, see:

* [Build an ASP.NET MVC App to Send SMS Messages](https://vonage.dev/3XGGLly)
* [Outbound SMS sample repository](https://github.com/Vonage-Community/blog-sms-csharp-realestate)

## Requirements

* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* Visual Studio with the ASP.NET and web development workload, or a compatible editor
* A [Vonage account](https://vonage.dev/4dtSoCc) and a Vonage virtual number that can receive SMS

## Set Up the Project

Clone this repository and change into the application directory:

```bash
git clone https://github.com/Vonage-Community/blog-messages-receive-csharp-real-estate.git
cd blog-messages-receive-csharp-real-estate/src
```

Restore dependencies and run the app:

```bash
dotnet restore
dotnet run
```

For Vonage application creation, private-key setup, and the existing outbound-SMS flow, use the [tutorial about sending an SMS](https://vonage.dev/3XGGLly) and its [sample repository](https://github.com/Vonage-Community/blog-sms-csharp-realestate).

## Credentials Template

The application uses a Vonage Application ID and private key. Keep your local credentials and private key out of Git.

1. Create the Vonage application and generate its key pair by following the [outbound-SMS tutorial](https://vonage.dev/3XGGLly).
2. Save the downloaded private key as `private.key` in `src`, next to `SalesLead.csproj`.
3. Copy and rename the template to make your local credentials file:
   
   ```bash
   cp Domain/Credentials.cs.example Domain/Credentials.cs
   ```
4. Set your Application ID in `Domain/Credentials.cs`. Keep the template `Credentials.cs.example` limited to placeholder values.

## Try It Out!

1. Start the app with `dotnet run` and start your ngrok tunnel.
2. Make sure the Inbound URL in your Vonage application uses the current ngrok URL and ends in `/webhooks/inbound-message`.
3. From a mobile phone, send an SMS to your Vonage virtual number.
4. Check the terminal running the app. The inbound message payload should appear in cyan, and ngrok should show a successful HTTP 200 response:

```text
INBOUND SMS: ==>
{"to":"12015551497","from":"14155555262","channel":"sms","message_uuid":"a40aa668-dde7-476b-bc5d-451c9927e555","timestamp":"2026-12-03T00:37:54Z","usage":{"price":"0.0059","currency":"EUR"},"sms":{"num_messages":"1","count_total":"1"},"message_type":"text","text":"Hello? World!","context_status":"none","origin":{"network_code":"310090"},"_links":{"self":{"href":"https://api-us.vonage.com/v1/messages/a40aa668-dde7-476b-bc5d-451c9927e555"}}}
```

If you don't see the callback, confirm that the app and tunnel are still running and that the Vonage number is linked to the application.

## Further Reading and References

* [Build an ASP.NET MVC App to Send SMS Messages](https://vonage.dev/3XGGLly): Covers the outbound SMS setup this tutorial builds on.
* [Vonage ASP.NET MVC SMS sample](https://github.com/Vonage-Community/blog-sms-csharp-realestate): Companion repository for the existing outbound SMS application.
* [Receive an inbound message](https://vonage.dev/4kJCJCx): Official Messages API webhook guide for inbound messages.
* [Configure Messages API webhooks](https://vonage.dev/4zTybxd): Official instructions for setting the Inbound and Status webhook URLs.
* [Webhook concepts and signed webhook guidance](https://vonage.dev/3Vp7eU7): Explains webhook acknowledgements and verifying signed callbacks.

## License

This project is licensed under the Apache 2.0 License.
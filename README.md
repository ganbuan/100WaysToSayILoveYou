# 100 Ways to Say I Love You
Picture this: 

It's Valentine's Day, and you're writing a romantic note to partner with the bouquet of roses you've just bought. If you're like me, you know what to say but just can't find the right words. Thankfully, many reknowned writers and poets in history have written extensively about love, with much better prose.

This simple API returns a random quote about love from a repository of a hundred hand-picked lines from classical literature, poetry, contemporary novels, and songs.

Inspired by [no-as-a-service](https://github.com/hotheadhacker/no-as-a-service).

## Installation & Running Locally
### Prerequisites
- [Docker](https://www.docker.com/get-started)

Or for local development:
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Run the App
**Using Docker**
1. **Clone the repository**
```bash
git clone https://github.com/ganbuan/100WaysToSayILoveYou
cd 100WaysToSayILoveYou
```

2. **Build Docker Image**
```bash
docker build -t 100waystosayiloveyou .
```

3. **Run the container**
```bash
docker run -d --name 100waystosayiloveyou -p 8080:8080 100waystosayiloveyou
```

4. **Access the API**
Open `http://localhost:8080/ily` in your browser or use curl:
```bash
curl http://localhost:8080/ily
```

**Using .NET (without Docker)**
1. **Clone and navigate to the repository**
```bash
git clone https://github.com/ganbuan/100WaysToSayILoveYou
cd 100WaysToSayILoveYou
```

2. **Run the application**
```bash
dotnet run
```

3. **Access the API**
The API will be available at `http://localhost:5000/ily`

## API Usage
### Get a Random Love Quote

**Endpoint:** `GET /ily`

**Example Response:**
```json
{
  "quote": "I love you without knowing how, or when, or from where. -Pablo Neruda"
}
```

## Troubleshooting
### Port Already in Use
If port 8080 is already in use, you can change it when running Docker:
```bash
docker run -d -p 8081:8080 100waystosayiloveyou
```

### Docker Build Issues
If you encounter build issues, try cleaning Docker cache:
```bash
docker stop 100waystosayiloveyou && docker rm 100waystosayiloveyou
docker build --no-cache -t 100waystosayiloveyou .
docker run -d -p 8080:8080 100waystosayiloveyou
```

## Tech Stack
+ **Framework**: ASP.NET Core (Minimal API)
+ **Runtime**: .NET 10
+ **Containerization**: Docker

## Contributing
Contributions are welcome! Please feel free to submit a Pull Request.

## License
This project is open source and published as part of my personal portfolio.

## Acknowledgements
For questions or feedback, please open an issue in the repository.

i## gas station finder

small dotnet mvc project for class embedding a google maps map and marking the cheapest gas stations nearby based on their price per regular, caching into a local db

## instructions

clone the project

```

git clone https://github.com/bapboi/gaslookup/

cd gastrackerapp
```

osx/linux:
create a venv in gasbuddy-mcp-price-tracker

```

```

cd gaspricelookup/gasbuddy-mcp-price-tracker
python3 -m venv venv
source venv/bin/activate
pip install -r requirements.txt

```

```

rename appsettings.example.json or make a new appsettings.json and add your api key in

```

```

{
"GoogleSettings": { "ApiKey": "YOUR_ACTUAL_KEY_HERE" }
}

```

```

to run the program,

```
dotnet run
```

## Credits

- gas price tracker: gasbuddy-mcp-price-tracker by jimmytwei (https://github.com/jimmytwei/gasbuddy-mcp-price-tracker)
- maps data: google maps platform

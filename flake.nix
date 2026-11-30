{
  inputs = {
    nixpkgs.url = "github:NixOS/Nixpkgs/nixos-unstable";
  };
  outputs =
    inputs:
    let
      fsys =
        f:
        inputs.nixpkgs.lib.attrsets.genAttrs [
          "x86_64-linux"
        ] (s: f s);

    in
    {
      devShells = fsys (
        a:
        let
          pkgs = import inputs.nixpkgs {
            system = a;
          };
        in
        {
          default = pkgs.mkShell {
            packages = [
              pkgs.dotnet-sdk_10
              pkgs.dotnet-aspnetcore_10
              pkgs.sqlite-interactive
            ];
          };
        }
      );

      packages = fsys (
        a:
        let
          pkgs = import inputs.nixpkgs { system = a; };
        in
        {
          default = pkgs.buildDotnetModule {
            pname = "miniprojekti";
            version = "0.1";
            src = ./.;
            projectFile = "miniprojekti.csproj";
            dotnet-sdk = pkgs.dotnet-sdk_10;
            dotnet-runtime = pkgs.dotnet-aspnetcore_10;
            nugetDeps = ./devops/nix/deps.json;

            meta = {
              mainProgram = "miniprojekti";
            };
          };
        }
      );
    };
}

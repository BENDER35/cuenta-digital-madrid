import Foundation
import CuentaDigitalAppCore

// CLI entry for quick self-check on macOS/Linux when building the package.
// The actual iOS UI is provided in the SwiftUI sources below (ContentView/App).
@main
struct Main {
    static func main() {
        let args = CommandLine.arguments
        if args.contains("--check") || args.contains("--test") {
            let r = MadridCatalog.selfCheck()
            for m in r.messages { print(m) }
            exit(r.ok ? 0 : 1)
        }
        print("CuentaDigitalApp core cargado. Usa --check para autocomprobación.")
        print("Servicios: \(MadridCatalog.services.count), métodos: \(AuthMethod.allCases.count)")
    }
}

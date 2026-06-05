import { useEffect, useState } from "react";
import type { Product } from "../types";

export const Dashboard: React.FC = () => {
    const [product, setProduct] = useState<Product | null>(null);
    const [loading, setLoading] = useState<boolean>(true);

    useEffect(() => {
        const fetchProduct = async () => {
            try {
                const res = await fetch('http://localhost:5001/api/catalog/1');
                const data = await res.json();
                setProduct(data);
            } catch (err) {
                console.error("Failed fetching catalog", err);
            } finally {
                setLoading(false);
            }
        };
        fetchProduct()
    }, []);

    if(loading) return <div className="text-center p-10 font-semibold text-slate-500">Loading system nodes...</div>;

    return (
        <div className="min-h-screen bg-slate-900 text-slate-100 p-4 sm:p-6 lg:p-8">
            {/* container tracting adaptive max-widths */}
            <div className="max-w-7xl mx-auto">
                <header className="mb-8 flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 border-b border-slate-800 pb-6">
                    <div>
                        <h1 className="text-2xl sm:text-3xl lg:text-4xl font-extrabold tracking-tight text-white">
                            ⚡ Flash Drop Engine         
                        </h1>
                        <p className="text-xs sm:text-sm text-slate-400 mt-1"></p>
                    </div>
                    <span className="px-3 py-3 text-xs font-mono font-bold uppercase tracking-wider bg-emerald-500/10 border border-emerald-500/20 rounded-full">
                        System Live
                    </span>
                </header>

                {/* responsive layout grid matrix */}
                {/* mobile: 1 col | tablet (md): 2 cols | desktop(lg): 3 cols */}
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">

                    {/* Product Live View Card */}
                    <div>
                        <div>
                            <div className="flex justify-between items-start mb-4">
                                <h3 className="text-xl font-bold text-white">{product?.name || "Premium Item Drop"}</h3>
                                <span className="text-lg font-mono text-emerald-400">R {product?.price}</span>
                            </div>
                            <p className="text-sm text-slate-400 mb-6">
                                Distributed messaging pipelines sync real-time inventory decreases instantly back to database instances.
                            </p>
                        </div>

                        <div>
                            <div className="flex justify-between items-center mb-4 text-xs font-mono">
                                <span className="text-slate-400">AVAILABLE STOCK:</span>
                                <span className={`font-bold ${product && product.stock > 0 ? 'text-amber-400' : 'text-rose-500'}`}>
                                    {product?.stock} units left
                                </span>
                            </div>
                            <button className="w-full bg-blue-600 hover:bg-blue-500 active:bg-blue-700 text-white font-semibold py-3 px-4 rounded-xl duration-150 ease-in-out shadow-lg shadow-blue-600/20">
                                Secure Order Instantaneously
                            </button>
                        </div>
                    </div>
                    
                    {/* Microservices Metrics Box */}
                    <div className="bg-slate-800/40 border border-slate-800 rounded-2xl p-6 md:col-span-1 lg:col-span-2">
                        <h4 className="text-sm font-bold text-slate-400 uppercase tracking-wider mb-4">Live Microservices Cluster Matrix</h4>
                        <div className="space-y-3">
                            {[
                                {name: 'Catalog.Api Service', status: 'Online', port: '5001'},
                                {name: 'Ordering.Api Service', status: 'Online', port: '5002'},
                                {name: 'RabbitMQ Message Broker', status: 'Idle', port: '5672'}
                            ].map((service, idx) => (
                                <div key={idx} className="flex justify-between items-center p-3 bg-slate-900/50 rounded-xl border border-slate-800/80">
                                    <span className="text-sm font-medium text-slate-300">{service.name}</span>
                                    <div className="flex items-center gap-3">
                                        <span className="text-xs font-mono text-slate-500">{service.port}</span>
                                        <span className="h-2 w-2 rounded-full bg-emerald-500"></span>
                                    </div>
                                </div>
                            ))}
                        </div>
                    </div>

                </div>
            </div>
        </div>
    );
};
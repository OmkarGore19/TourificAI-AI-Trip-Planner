import React, { useEffect, useState } from "react";
import { Button } from "../ui/button";
import {
  Popover,
  PopoverTrigger,
  PopoverContent,
} from "@/components/ui/popover";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import api from "@/service/api";
import { toast } from "sonner";
import { AiOutlineLoading } from "react-icons/ai";

function Header() {
  const [user, setUser] = useState(null);
  const [openDialog, setOpenDialog] = useState(false);
  const [isLogin, setIsLogin] = useState(true);
  const [loading, setLoading] = useState(false);

  // Form State
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [fullName, setFullName] = useState("");

  useEffect(() => {
    // Check if user is authenticated via HttpOnly cookie
    api.get("/auth/me")
      .then(response => {
        setUser(response.data);
      })
      .catch(error => {
        console.log("User not logged in");
        setUser(null);
      });
  }, []);

  const handleAuth = async () => {
    if (!email || !password || (!isLogin && !fullName)) {
      toast("Please fill all required fields");
      return;
    }

    setLoading(true);
    try {
      const endpoint = isLogin ? "/auth/login" : "/auth/register";
      const payload = isLogin 
        ? { email, password } 
        : { fullName, email, password };

      const response = await api.post(endpoint, payload);
      setUser(response.data);
      setOpenDialog(false);
      toast(isLogin ? "Logged in successfully!" : "Registered successfully!");
    } catch (error) {
      toast(error.response?.data?.message || "Authentication failed");
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = async () => {
    try {
      await api.post("/auth/logout");
      setUser(null);
      toast("Logged out successfully");
      window.location.href = "/";
    } catch (error) {
      toast("Logout failed");
    }
  };

  return (
    <div className="px-5 sm:px-10 md:px-32 lg:px-56 xl:px-72 py-4 shadow-sm flex justify-between items-center font-ubuntu">
      {/* Logo */}
      <a href="/">
        <img
          src="/logo.png"
          alt="Logo"
          className="w-[100px] md:w-[150px] mb-2 md:mb-0"
        />
      </a>

      <div className="flex items-center gap-2">
        {user ? (
          <div className="flex gap-3">
            <a href="/create-trip">
              <Button variant="outline" className="w-full mb-1 rounded-3xl">
                + Create Trip
              </Button>
            </a>
            <Popover>
              <PopoverTrigger>
                <div className="h-9 w-9 bg-black text-white flex items-center justify-center rounded-full cursor-pointer text-lg font-bold">
                  {user.fullName ? user.fullName.charAt(0).toUpperCase() : "U"}
                </div>
              </PopoverTrigger>
              <PopoverContent className="flex flex-col items-start">
                <a href="/my-trips">
                  <Button variant="link" className="w-full text-black">
                    My Trips
                  </Button>
                </a>
                <hr width="100%" color="gray" />
                <Button
                  variant="link"
                  onClick={handleLogout}
                  className="cursor-pointer mb-2 text-red-600"
                >
                  Logout
                </Button>
              </PopoverContent>
            </Popover>
          </div>
        ) : (
          <Button
            className="text-sm sm:text-base"
            onClick={() => setOpenDialog(true)}
          >
            Sign In
          </Button>
        )}
      </div>

      {/* Dialog for Custom Email/Password Auth */}
      <Dialog open={openDialog} onOpenChange={setOpenDialog}>
        <DialogContent>
          <DialogHeader>
            <DialogDescription>
              <img
                src="/logo.png"
                alt="Logo"
                className="w-[100px] md:w-[150px]"
              />
              <h2 className="font-bold text-lg mt-7 text-black">
                {isLogin ? "Sign In" : "Create Account"}
              </h2>
              <p className="mb-5">
                {isLogin ? "Welcome back! Please sign in to continue." : "Sign up to start planning your perfect trips."}
              </p>
              
              <div className="flex flex-col gap-4">
                {!isLogin && (
                  <Input 
                    placeholder="Full Name" 
                    value={fullName}
                    onChange={(e) => setFullName(e.target.value)}
                  />
                )}
                <Input 
                  type="email" 
                  placeholder="Email" 
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                />
                <Input 
                  type="password" 
                  placeholder="Password" 
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                />
                
                <Button className="w-full mt-2" onClick={handleAuth} disabled={loading}>
                  {loading ? <AiOutlineLoading className="animate-spin h-5 w-5" /> : (isLogin ? "Sign In" : "Sign Up")}
                </Button>
              </div>

              <div className="mt-4 text-center">
                <span className="text-gray-600">
                  {isLogin ? "Don't have an account? " : "Already have an account? "}
                </span>
                <span 
                  className="text-black font-bold cursor-pointer hover:underline"
                  onClick={() => setIsLogin(!isLogin)}
                >
                  {isLogin ? "Sign Up" : "Sign In"}
                </span>
              </div>
            </DialogDescription>
          </DialogHeader>
        </DialogContent>
      </Dialog>
    </div>
  );
}

export default Header;
